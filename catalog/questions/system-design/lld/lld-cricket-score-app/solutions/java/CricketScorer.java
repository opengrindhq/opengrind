import java.util.List;

/** The class the tests call. It only passes calls along and turns a refusal into false. */
class CricketScorer {
    private final Innings innings;

    public CricketScorer(int maxOvers) {
        innings = new Innings(new Rules(maxOvers));
    }

    public boolean ball(String batter, String bowler, int runs) {
        return innings.record(new Delivery("run", batter, bowler, runs));
    }

    public boolean extra(String kind, String batter, String bowler, int runs) {
        Delivery d = new Delivery(kind, batter, bowler, runs);
        return d.isExtra() && innings.record(d);
    }

    public boolean wicket(String batter, String bowler, String how, int runs) {
        Delivery d = new Delivery(how, batter, bowler, runs);
        return d.isDismissal() && innings.record(d);
    }

    public boolean correct(int number, String kind, String batter, String bowler, int runs) {
        return innings.correct(number, new Delivery(kind, batter, bowler, runs));
    }

    public boolean undo() {
        return innings.undo();
    }

    public List<String> entries() {
        return innings.entries();
    }

    public int total() {
        return innings.card.total();
    }

    public String overs() {
        return innings.card.overs();
    }

    public String state() {
        return innings.card.state();
    }

    public int extras() {
        return innings.card.extras();
    }

    public String batterLine(String name) {
        return innings.card.batterLine(name);
    }

    public String bowlerLine(String name) {
        return innings.card.bowlerLine(name);
    }

    public int wickets() {
        return innings.card.wickets();
    }

    public int bowlerWickets(String name) {
        return innings.card.bowlerWickets(name);
    }

    public boolean isOut(String name) {
        return innings.card.isOut(name);
    }

    public String score() {
        return innings.card.score();
    }
}
