import java.util.HashMap;
import java.util.Map;

/** Every total, built by applying deliveries one by one. */
class Scorecard {
    private final Rules rules;
    private int runs = 0;
    private int lost = 0;
    private int extraRuns = 0;
    private int legalBalls = 0;
    private int inOver = 0;
    private String openBowler = "";
    private String lastBowler = "";
    private final Map<String, BatterLine> batters = new HashMap<>();
    private final Map<String, BowlerLine> bowlers = new HashMap<>();

    Scorecard(Rules rules) {
        this.rules = rules;
    }

    static String oversText(int balls) {
        return (balls / 6) + "." + (balls % 6);
    }

    boolean closed() {
        int limit = rules.ballLimit();
        return lost >= rules.wicketsToClose || (limit > 0 && legalBalls >= limit);
    }

    boolean accepts(Delivery d) {
        if (!d.valid() || closed()) {
            return false;
        }
        if (bowlers.containsKey(d.batter) || batters.containsKey(d.bowler)) {
            return false;
        }
        BatterLine batter = batters.get(d.batter);
        if (batter != null && batter.out) {
            return false;
        }
        if (!openBowler.isEmpty()) {
            return d.bowler.equals(openBowler);
        }
        return !d.bowler.equals(lastBowler);
    }

    void apply(Delivery d) {
        BatterLine batter = batters.computeIfAbsent(d.batter, k -> new BatterLine());
        BowlerLine bowler = bowlers.computeIfAbsent(d.bowler, k -> new BowlerLine());
        if (openBowler.isEmpty()) {
            openBowler = d.bowler;
        }
        runs += d.teamRuns();
        extraRuns += d.extraRuns();
        batter.runs += d.batterRuns();
        if (d.faced()) {
            batter.balls++;
        }
        bowler.runs += d.bowlerRuns();
        if (d.isDismissal()) {
            lost++;
            batter.out = true;
            if (d.bowlerWicket()) {
                bowler.wickets++;
            }
        }
        if (d.legal()) {
            bowler.balls++;
            legalBalls++;
            inOver++;
            if (inOver == 6) {
                inOver = 0;
                lastBowler = openBowler;
                openBowler = "";
            }
        }
    }

    int total() {
        return runs;
    }

    String overs() {
        return oversText(legalBalls);
    }

    String state() {
        return closed() ? "closed" : "live";
    }

    int extras() {
        return extraRuns;
    }

    int wickets() {
        return lost;
    }

    String batterLine(String name) {
        BatterLine line = batters.get(name);
        return line == null ? "0/0" : line.runs + "/" + line.balls;
    }

    String bowlerLine(String name) {
        BowlerLine line = bowlers.get(name);
        return line == null ? "0.0-0" : oversText(line.balls) + "-" + line.runs;
    }

    int bowlerWickets(String name) {
        BowlerLine line = bowlers.get(name);
        return line == null ? 0 : line.wickets;
    }

    boolean isOut(String name) {
        BatterLine line = batters.get(name);
        return line != null && line.out;
    }

    String score() {
        return runs + "/" + lost;
    }
}
