/** A condition and the value given to a request that meets it. */
class Rule {
    final Condition condition;
    final boolean value;

    Rule(Condition condition, boolean value) {
        this.condition = condition;
        this.value = value;
    }

    boolean matches(Context context) {
        return condition.test(context);
    }
}
