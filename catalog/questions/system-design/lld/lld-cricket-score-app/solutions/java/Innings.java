import java.util.ArrayList;
import java.util.List;

/** The ordered list of deliveries, and the scorecard built from them. */
class Innings {
    private final Rules rules;
    Scorecard card;
    private List<Delivery> log = new ArrayList<>();

    Innings(Rules rules) {
        this.rules = rules;
        this.card = new Scorecard(rules);
    }

    boolean record(Delivery d) {
        if (!card.accepts(d)) {
            return false;
        }
        card.apply(d);
        log.add(d);
        return true;
    }

    boolean correct(int number, Delivery d) {
        if (number < 1 || number > log.size()) {
            return false;
        }
        List<Delivery> changed = new ArrayList<>(log);
        changed.set(number - 1, d);
        return replay(changed);
    }

    boolean undo() {
        if (log.isEmpty()) {
            return false;
        }
        return replay(new ArrayList<>(log.subList(0, log.size() - 1)));
    }

    List<String> entries() {
        List<String> lines = new ArrayList<>();
        for (int i = 0; i < log.size(); i++) {
            lines.add(log.get(i).line(i + 1));
        }
        return lines;
    }

    private boolean replay(List<Delivery> deliveries) {
        Scorecard fresh = new Scorecard(rules);
        for (Delivery d : deliveries) {
            if (!fresh.accepts(d)) {
                return false;
            }
            fresh.apply(d);
        }
        card = fresh;
        log = deliveries;
        return true;
    }
}
