using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace EfTestingGuard.Analyzers
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class AvoidMockingDbSetAnalyzer : DiagnosticAnalyzer
    {
        private static readonly DiagnosticDescriptor Rule = new(
            id: DiagnosticIds.AvoidMockingDbSet,
            title: "Avoid mocking DbSet<T> for query behavior",
            messageFormat: "Avoid mocking DbSet<T> for query behavior. Prefer a real provider-backed test or mock your own abstraction.",
            category: DiagnosticCategories.Testing,
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description: "Mocking DbSet<T> does not reliably validate EF Core query translation or provider behavior.");

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSyntaxNodeAction(AnalyzeObjectCreation, Microsoft.CodeAnalysis.CSharp.SyntaxKind.ObjectCreationExpression);
        }

        private static void AnalyzeObjectCreation(SyntaxNodeAnalysisContext context)
        {
            var objectCreation = (ObjectCreationExpressionSyntax)context.Node;

            if (objectCreation.Type is not GenericNameSyntax genericType)
            {
                return;
            }

            if (genericType.Identifier.ValueText != "Mock")
            {
                return;
            }

            if (genericType.TypeArgumentList.Arguments.Count != 1)
            {
                return;
            }

            var mockedTypeSyntax = genericType.TypeArgumentList.Arguments[0];

            if (context.SemanticModel.GetTypeInfo(mockedTypeSyntax, context.CancellationToken).Type is not INamedTypeSymbol mockedType)
            {
                return;
            }

            if (mockedType.Name != "DbSet")
            {
                return;
            }

            if (mockedType.ContainingNamespace.ToDisplayString() != "Microsoft.EntityFrameworkCore")
            {
                return;
            }

            var diagnostic = Diagnostic.Create(Rule, objectCreation.GetLocation());
            context.ReportDiagnostic(diagnostic);
        }
    }
}
