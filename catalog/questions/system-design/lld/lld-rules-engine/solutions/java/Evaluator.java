import java.util.ArrayList;
import java.util.List;

/** Turns the rule book and the records into verdicts, without knowing which kinds exist. */
class Evaluator {
    private final RuleBook book;
    private final ItemStore items;

    Evaluator(RuleBook book, ItemStore items) {
        this.book = book;
        this.items = items;
    }

    String verdict(String recordId, String ruleId) {
        Item item = items.get(recordId);
        RuleSlot slot = book.get(ruleId);
        if (item == null || slot == null) {
            return "";
        }
        return judge(item, slot);
    }

    List<String> triggered(String recordId) {
        List<String> ids = new ArrayList<>();
        Item item = items.get(recordId);
        if (item == null) {
            return ids;
        }
        for (RuleSlot slot : book.all()) {
            if (Verdict.TRIGGERED.equals(judge(item, slot))) {
                ids.add(slot.id);
            }
        }
        return ids;
    }

    List<String> flagged(String ruleId) {
        return recordsWith(ruleId, Verdict.TRIGGERED);
    }

    List<String> failed(String ruleId) {
        return recordsWith(ruleId, Verdict.ERROR);
    }

    private List<String> recordsWith(String ruleId, String wanted) {
        List<String> ids = new ArrayList<>();
        RuleSlot slot = book.get(ruleId);
        if (slot == null) {
            return ids;
        }
        for (Item item : items.all()) {
            if (wanted.equals(judge(item, slot))) {
                ids.add(item.id);
            }
        }
        return ids;
    }

    private String judge(Item item, RuleSlot slot) {
        return slot.on ? slot.rule.check(item, items) : Verdict.OFF;
    }
}
