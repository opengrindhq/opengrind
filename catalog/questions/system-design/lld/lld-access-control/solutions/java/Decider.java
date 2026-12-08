import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Settles every check in one fixed order: deny rules, role grants, allow rules, deny. */
class Decider {
    private final RoleGraph roles;
    private final RuleSet rules;
    private final Map<String, String> owners = new HashMap<>();

    Decider(RoleGraph roles, RuleSet rules) {
        this.roles = roles;
        this.rules = rules;
    }

    boolean setOwner(String resource, String user) {
        if (resource.isEmpty() || user.isEmpty()) {
            return false;
        }
        owners.put(resource, user);
        return true;
    }

    String decide(String user, String resource, String action, long at) {
        if (user.isEmpty() || resource.isEmpty() || action.isEmpty() || at < 0) {
            return "deny default";
        }
        Request request = new Request(user, resource, action, at, owners.getOrDefault(resource, ""));
        List<Rule> hits = rules.applicable(request);
        for (Rule rule : hits) {
            if (!rule.allow) {
                return "deny rule " + rule.id;
            }
        }
        if (roles.allows(user, resource, action)) {
            return "allow permission";
        }
        if (!hits.isEmpty()) {
            return "allow rule " + hits.get(0).id;
        }
        return "deny default";
    }
}
