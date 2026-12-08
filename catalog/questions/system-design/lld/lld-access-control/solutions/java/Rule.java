/** One allow or deny, for a resource and action pattern, with a condition. */
class Rule {
    final String id;
    final boolean allow;
    final String resource;
    final String action;
    final Condition condition;

    Rule(String id, boolean allow, String resource, String action, Condition condition) {
        this.id = id;
        this.allow = allow;
        this.resource = resource;
        this.action = action;
        this.condition = condition;
    }

    boolean applies(Request request) {
        return (resource.equals("*") || resource.equals(request.resource))
            && (action.equals("*") || action.equals(request.action))
            && condition.holds(request);
    }
}
