
namespace Kof.Oms.Integration.EDI.Test;

public class BuilderTest
{
    [Fact]
    public async Task CreateClient_ValidRequest_ReturnsSuccess()
    {
        TeamMember rootMember = TeamMember.Create("1", "CIO Thomas Jackson")
            .AddSubordinate("2", "Manager Sarah Connor", builder =>
            {
                builder.AddSubordinate("3", "Employee John Doe");
            });

        Assert.NotNull(rootMember);
        Assert.Equal("1", rootMember.Id);
        Assert.Equal("CIO Thomas Jackson", rootMember.Name);
        Assert.Single(rootMember.TeamMembers);
        Assert.Equal("2", rootMember.TeamMembers[0].Id);
        Assert.Equal("Manager Sarah Connor", rootMember.TeamMembers[0].Name);
        Assert.Single(rootMember.TeamMembers[0].TeamMembers);
        Assert.Equal("3", rootMember.TeamMembers[0].TeamMembers[0].Id);
        Assert.Equal("Employee John Doe", rootMember.TeamMembers[0].TeamMembers[0].Name);
    }

    public class TeamMember
    {
        public string Id { get; private set; }
        public string Name { get; private set; }

        private TeamMember(string id, string name)
        {
            Id = id;
            Name = name;
        }
        public List<TeamMember> TeamMembers { get; } = [];

        public static TeamMemberBuilder Create(string id, string name) =>
            new TeamMemberBuilder(new TeamMember(id, name));


        public class TeamMemberBuilder
        {
            private readonly TeamMember _root;

            public TeamMemberBuilder(TeamMember root)
            {
                _root = root;
            }

            public TeamMemberBuilder AddSubordinate(string id, string name)
            {
                var subordinate = TeamMember.Create(id, name);
                _root.TeamMembers.Add(subordinate);
                return this;
            }

            public TeamMemberBuilder AddSubordinate(string id, string name, Action<TeamMemberBuilder> baction)
            {
                TeamMemberBuilder e = new TeamMemberBuilder(TeamMember.Create(id, name));
                baction(e);
                _root.TeamMembers.Add(e.Build());
                return this;
            }

            public TeamMember Build() =>
            _root;

            public static implicit operator TeamMember(TeamMemberBuilder builder) =>
                builder.Build();
        }
    }
}



public class Funcionario
{
    public string Id { get; private set; }
    public string Nome { get; private set; }
    public List<Funcionario> Subordinados { get; } = new List<Funcionario>();
    public Funcionario(string id, string nome)
    {
        Id = id;
        Nome = nome;
    }

    public static FuncionarioBuilder Create(string id, string nome) =>
        new FuncionarioBuilder(new Funcionario(id, nome));

    public class FuncionarioBuilder
    {
        private readonly Funcionario _root;

        public FuncionarioBuilder(Funcionario root)
        {
            _root = root;
        }

        public FuncionarioBuilder AddSubordinado(string id, string nome)
        {
            var s = Funcionario.Create(id, nome);
            _root.Subordinados.Add(s);
            return this;
        }

        public FuncionarioBuilder AddSubordinado(string id, string nome, Action<FuncionarioBuilder> baction)
        {
            var f = Funcionario.Create(id, nome);
            baction(f);
            _root.Subordinados.Add(f.Build());
            return this;
        }

        public Funcionario Build() =>
            _root;

        public static implicit operator Funcionario(FuncionarioBuilder f) =>
            f.Build();
    }
}