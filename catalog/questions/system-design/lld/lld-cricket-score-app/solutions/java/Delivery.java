import java.util.List;

/** One delivery as the scorer saw it, and who gets which runs from it. */
class Delivery {
    static final List<String> EXTRAS = List.of("wide", "noball", "bye", "legbye");
    static final List<String> DISMISSALS = List.of("bowled", "caught", "lbw", "stumped", "runout");

    final String kind;
    final String batter;
    final String bowler;
    final int runs;

    Delivery(String kind, String batter, String bowler, int runs) {
        this.kind = kind;
        this.batter = batter;
        this.bowler = bowler;
        this.runs = runs;
    }

    boolean valid() {
        boolean known = kind.equals("run") || EXTRAS.contains(kind) || DISMISSALS.contains(kind);
        return known && !batter.isEmpty() && !bowler.isEmpty() && !batter.equals(bowler) && runs >= 0 && runs <= 6;
    }

    boolean isExtra() {
        return EXTRAS.contains(kind);
    }

    boolean isDismissal() {
        return DISMISSALS.contains(kind);
    }

    boolean legal() {
        return !kind.equals("wide") && !kind.equals("noball");
    }

    boolean faced() {
        return !kind.equals("wide");
    }

    int teamRuns() {
        return kind.equals("wide") || kind.equals("noball") ? runs + 1 : runs;
    }

    int extraRuns() {
        if (kind.equals("wide")) {
            return runs + 1;
        }
        if (kind.equals("noball")) {
            return 1;
        }
        if (kind.equals("bye") || kind.equals("legbye")) {
            return runs;
        }
        return 0;
    }

    int batterRuns() {
        return kind.equals("wide") || kind.equals("bye") || kind.equals("legbye") ? 0 : runs;
    }

    int bowlerRuns() {
        return kind.equals("bye") || kind.equals("legbye") ? 0 : teamRuns();
    }

    boolean bowlerWicket() {
        return isDismissal() && !kind.equals("runout");
    }

    String line(int number) {
        return number + " " + kind + " " + batter + " " + bowler + " " + runs;
    }
}
