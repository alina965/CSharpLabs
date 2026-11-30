using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace laba.Data.Migrations;

public partial class InitialSemesterSnapshots : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE IF NOT EXISTS semester_snapshots
            (
                session_id uuid NOT NULL,
                day integer NOT NULL,
                state jsonb NOT NULL,
                saved_at timestamptz NOT NULL DEFAULT now(),
                CONSTRAINT "PK_semester_snapshots" PRIMARY KEY (session_id, day),
                CONSTRAINT "CK_semester_snapshots_day" CHECK (day >= 0)
            );

            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM pg_constraint
                    WHERE conrelid = 'semester_snapshots'::regclass
                      AND conname = 'semester_snapshots_pkey') THEN
                    ALTER TABLE semester_snapshots RENAME CONSTRAINT
                        semester_snapshots_pkey TO "PK_semester_snapshots";
                END IF;
                IF EXISTS (SELECT 1 FROM pg_constraint
                    WHERE conrelid = 'semester_snapshots'::regclass
                      AND conname = 'semester_snapshots_day_check') THEN
                    ALTER TABLE semester_snapshots RENAME CONSTRAINT
                        semester_snapshots_day_check TO "CK_semester_snapshots_day";
                END IF;
            END $$;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "semester_snapshots");
    }
}
