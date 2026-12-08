import java.util.Objects;

/** One resource and action pair, where * means any. */
class Permission {
    final String resource;
    final String action;

    Permission(String resource, String action) {
        this.resource = resource;
        this.action = action;
    }

    boolean matches(String requestResource, String requestAction) {
        return (resource.equals("*") || resource.equals(requestResource))
            && (action.equals("*") || action.equals(requestAction));
    }

    @Override
    public boolean equals(Object other) {
        if (!(other instanceof Permission)) {
            return false;
        }
        Permission p = (Permission) other;
        return resource.equals(p.resource) && action.equals(p.action);
    }

    @Override
    public int hashCode() {
        return Objects.hash(resource, action);
    }
}
