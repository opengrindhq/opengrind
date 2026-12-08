import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.TreeSet;

/** Roles, their parents and grants, and which user holds which role. */
class RoleGraph {
    private final Map<String, Role> roles = new LinkedHashMap<>();
    private final Map<String, Set<String>> assigned = new HashMap<>();
    private final Map<String, Set<Permission>> cache = new HashMap<>();

    boolean addRole(String name) {
        if (name.isEmpty() || roles.containsKey(name)) {
            return false;
        }
        roles.put(name, new Role(name));
        return true;
    }

    boolean grant(String role, String resource, String action) {
        Role found = roles.get(role);
        if (found == null || resource.isEmpty() || action.isEmpty()) {
            return false;
        }
        if (!found.grants.add(new Permission(resource, action))) {
            return false;
        }
        cache.clear();
        return true;
    }

    boolean revoke(String role, String resource, String action) {
        Role found = roles.get(role);
        if (found == null || !found.grants.remove(new Permission(resource, action))) {
            return false;
        }
        cache.clear();
        return true;
    }

    boolean assign(String user, String role) {
        if (user.isEmpty() || !roles.containsKey(role)) {
            return false;
        }
        return assigned.computeIfAbsent(user, k -> new HashSet<>()).add(role);
    }

    boolean unassign(String user, String role) {
        Set<String> held = assigned.get(user);
        return held != null && held.remove(role);
    }

    boolean addParent(String role, String parent) {
        Role child = roles.get(role);
        Role above = roles.get(parent);
        if (child == null || above == null || role.equals(parent)) {
            return false;
        }
        if (reach(parent).contains(role) || child.parents.contains(parent)) {
            return false;
        }
        child.parents.add(parent);
        cache.clear();
        return true;
    }

    boolean removeParent(String role, String parent) {
        Role child = roles.get(role);
        if (child == null || !child.parents.remove(parent)) {
            return false;
        }
        cache.clear();
        return true;
    }

    boolean removeRole(String name) {
        if (roles.remove(name) == null) {
            return false;
        }
        for (Role role : roles.values()) {
            role.parents.remove(name);
        }
        for (Set<String> held : assigned.values()) {
            held.remove(name);
        }
        cache.clear();
        return true;
    }

    List<String> effectiveRoles(String user) {
        Set<String> found = new TreeSet<>();
        for (String role : assigned.getOrDefault(user, Set.of())) {
            found.addAll(reach(role));
        }
        return new ArrayList<>(found);
    }

    boolean allows(String user, String resource, String action) {
        for (String role : assigned.getOrDefault(user, Set.of())) {
            for (Permission p : permissionsOf(role)) {
                if (p.matches(resource, action)) {
                    return true;
                }
            }
        }
        return false;
    }

    /** The role and every role above it. */
    private Set<String> reach(String role) {
        Set<String> seen = new TreeSet<>();
        Deque<String> stack = new ArrayDeque<>();
        stack.push(role);
        while (!stack.isEmpty()) {
            String name = stack.pop();
            Role found = roles.get(name);
            if (found == null || !seen.add(name)) {
                continue;
            }
            for (String parent : found.parents) {
                stack.push(parent);
            }
        }
        return seen;
    }

    private Set<Permission> permissionsOf(String role) {
        Set<Permission> everything = cache.get(role);
        if (everything == null) {
            everything = new HashSet<>();
            for (String name : reach(role)) {
                everything.addAll(roles.get(name).grants);
            }
            cache.put(role, everything);
        }
        return everything;
    }
}
