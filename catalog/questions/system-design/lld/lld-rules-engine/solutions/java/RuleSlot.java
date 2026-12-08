/** One configured rule, with its id and whether it is switched on. */
class RuleSlot {
    final String id;
    final Rule rule;
    boolean on = true;

    RuleSlot(String id, Rule rule) {
        this.id = id;
        this.rule = rule;
    }
}
