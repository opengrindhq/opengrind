import java.util.List;

/** The class the tests call. It only passes calls along. */
class RulesEngine {
    private final RuleBook book = new RuleBook();
    private final ItemStore items = new ItemStore();
    private final Evaluator evaluator = new Evaluator(book, items);

    public RulesEngine() {
    }

    public boolean addRule(String ruleId, String kind, List<String> params) {
        return book.add(ruleId, kind, params);
    }

    public boolean addRecord(String recordId, String owner, String category, long cents, int month) {
        return items.add(new Item(recordId, owner, category, cents, month, false));
    }

    public String verdict(String recordId, String ruleId) {
        return evaluator.verdict(recordId, ruleId);
    }

    public List<String> triggered(String recordId) {
        return evaluator.triggered(recordId);
    }

    public List<String> flagged(String ruleId) {
        return evaluator.flagged(ruleId);
    }

    public long total(String owner, int month) {
        return items.total(owner, month);
    }

    public boolean addRawRecord(String recordId, String owner, String category, String amount, int month) {
        Long cents = Item.parseCents(amount);
        return items.add(new Item(recordId, owner, category, cents == null ? 0 : cents, month, cents == null));
    }

    public List<String> failed(String ruleId) {
        return evaluator.failed(ruleId);
    }

    public boolean disableRule(String ruleId) {
        return book.setOn(ruleId, false);
    }

    public boolean enableRule(String ruleId) {
        return book.setOn(ruleId, true);
    }
}
