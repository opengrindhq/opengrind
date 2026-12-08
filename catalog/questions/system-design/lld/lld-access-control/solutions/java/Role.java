import java.util.HashSet;
import java.util.Set;

/** A named role with its own grants and the roles it inherits from. */
class Role {
    final String name;
    final Set<Permission> grants = new HashSet<>();
    final Set<String> parents = new HashSet<>();

    Role(String name) {
        this.name = name;
    }
}
