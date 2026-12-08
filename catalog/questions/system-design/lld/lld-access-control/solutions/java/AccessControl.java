import java.util.List;

/** The class the tests call. It only passes calls along to the parts behind it. */
class AccessControl {
    private final RoleGraph roles = new RoleGraph();
    private final RuleSet rules = new RuleSet();
    private final Decider decider = new Decider(roles, rules);

    public AccessControl() {
    }

    public boolean addRole(String name) {
        return roles.addRole(name);
    }

    public boolean grant(String role, String resource, String action) {
        return roles.grant(role, resource, action);
    }

    public boolean assign(String user, String role) {
        return roles.assign(user, role);
    }

    public boolean unassign(String user, String role) {
        return roles.unassign(user, role);
    }

    public boolean check(String user, String resource, String action) {
        return allowed(decider.decide(user, resource, action, 0));
    }

    public boolean addParent(String role, String parent) {
        return roles.addParent(role, parent);
    }

    public List<String> effectiveRoles(String user) {
        return roles.effectiveRoles(user);
    }

    public boolean setOwner(String resource, String user) {
        return decider.setOwner(resource, user);
    }

    public boolean addRule(String ruleId, String effect, String kind, String resource, String action, long lo, long hi) {
        return rules.add(ruleId, effect, kind, resource, action, lo, hi);
    }

    public boolean removeRule(String ruleId) {
        return rules.remove(ruleId);
    }

    public boolean checkAt(String user, String resource, String action, long at) {
        return allowed(decider.decide(user, resource, action, at));
    }

    public String why(String user, String resource, String action, long at) {
        return decider.decide(user, resource, action, at);
    }

    public boolean revoke(String role, String resource, String action) {
        return roles.revoke(role, resource, action);
    }

    public boolean removeParent(String role, String parent) {
        return roles.removeParent(role, parent);
    }

    public boolean removeRole(String name) {
        return roles.removeRole(name);
    }

    private static boolean allowed(String decision) {
        return decision.startsWith("allow");
    }
}
