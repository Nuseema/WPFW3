
using System; // Haalt standaard C#-functionaliteit op. We gebruiken System hier onder andere voor DateTime.
using Microsoft.EntityFrameworkCore.Migrations; // Haalt de migration-functionaliteit van Entity Framework Core op.

#nullable disable // Schakelt de controle op nullable-referentietypes in dit bestand uit. Dit bestand is automatisch gegenereerd door Entity Framework Core.

namespace WPFW3.Migrations // Geeft aan dat deze klasse bij de namespace Migrations hoort.
{
    // public betekent dat deze klasse toegankelijk is vanuit andere onderdelen.
    // partial betekent dat een klasse eventueel over meerdere bestanden verdeeld kan zijn.
    // class betekent dat we een klasse aanmaken.
    // InitialCreate is de naam van deze migration.
    // : Migration betekent dat deze klasse erft van de Migration-basisklasse.
    // Deze migration bevat de eerste instructies om de database en tabellen aan te maken.
    public partial class InitialCreate : Migration
    {
        // Dit is de Up-methode.
        // Up wordt uitgevoerd wanneer deze migration wordt toegepast op de database.
        // migrationBuilder is een hulpmiddel waarmee we opdrachten voor de database kunnen beschrijven.
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // CreateTable betekent dat er een nieuwe databasetabel wordt aangemaakt.
            // name: "BlogPosts" geeft de tabel de naam BlogPosts.
            migrationBuilder.CreateTable(
                name: "BlogPosts",

                // Hier worden de kolommen van de tabel BlogPosts beschreven.
                columns: table => new
                {
                    // Id is een kolom van het type int (een geheel getal).
                    // nullable: false betekent dat deze kolom niet leeg mag zijn.
                    // Identity betekent dat SQL Server het ID automatisch ophoogt.
                    // "1, 1" betekent: begin bij 1 en tel steeds met 1 verder.
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    // Titel is een tekstkolom in de database.
                    // nvarchar(max) betekent dat er een grote hoeveelheid Unicode-tekst opgeslagen kan worden.
                    // nullable: false betekent dat deze kolom verplicht gevuld moet zijn.
                    Titel = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    // Inhoud is een tekstkolom waarin de volledige tekst van de blogpost wordt opgeslagen.
                    // Ook deze kolom mag niet leeg zijn volgens de database-instelling.
                    Inhoud = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    // Publicatiedatum slaat de publicatiedatum van de blogpost op.
                    // datetime2 is een SQL Server-type voor datum en tijd.
                    // nullable: false betekent dat er een waarde moet zijn.
                    Publicatiedatum = table.Column<DateTime>(type: "datetime2", nullable: false)
                },

                // Hier worden de beperkingen van de tabel ingesteld.
                constraints: table =>
                {
                    // PrimaryKey betekent primaire sleutel.
                    // Een primaire sleutel is een uniek veld waarmee je een record kunt herkennen.
                    // Hier is Id de primaire sleutel van BlogPosts.
                    table.PrimaryKey("PK_BlogPosts", x => x.Id);
                });


            // Hier wordt de tweede tabel aangemaakt: Projects.
            // Deze tabel bewaart de projecten uit jouw portfolio.
            migrationBuilder.CreateTable(
                name: "Projects",

                // Hier worden de kolommen van de tabel Projects beschreven.
                columns: table => new
                {
                    // Id is een geheel getal en wordt automatisch door SQL Server aangemaakt.
                    // Identity "1, 1" betekent dat het eerste ID 1 is en daarna steeds met 1 verhoogt.
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    // Titel bewaart de titel of naam van het project.
                    // nvarchar(max) is een teksttype in SQL Server.
                    // nullable: false betekent dat de kolom niet leeg mag zijn.
                    Titel = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    // Beschrijving bewaart de uitleg over het project.
                    Beschrijving = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    // Categorie bewaart de categorie van het project.
                    // Bijvoorbeeld: Schoolopdracht.
                    Categorie = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    // GitHubUrl bewaart de link naar de GitHub-pagina van het project.
                    GitHubUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),

                    // Datum bewaart de datum die bij het project hoort.
                    // datetime2 is een SQL Server-type voor datum en tijd.
                    Datum = table.Column<DateTime>(type: "datetime2", nullable: false)
                },

                // Hier wordt ingesteld welke kolom de primaire sleutel van Projects is.
                constraints: table =>
                {
                    // Id is de primaire sleutel van de tabel Projects.
                    // Daardoor heeft ieder project een eigen uniek ID.
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });
        }


        // Dit is de Down-methode.
        // Down wordt uitgevoerd wanneer je deze migration terugdraait.
        // Het tegenovergestelde van Up dus.
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // DropTable verwijdert een volledige tabel uit de database.
            // Hier wordt de tabel BlogPosts verwijderd.
            migrationBuilder.DropTable(
                name: "BlogPosts");

            // Hier wordt de tabel Projects verwijderd.
            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
