import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.regex.Pattern;

/** What a release requires: a package name and the range of its versions that will do. */
final class Requirement {
    static final Pattern NAME = Pattern.compile("[a-z0-9][a-z0-9-]*");

    final String name;      // a package name, such as "log"
    final Range wanted;     // the range of its versions that will do

    Requirement(String name, Range wanted) {
        this.name = name;
        this.wanted = wanted;
    }

    @Override
    public String toString() {
        return name + " " + wanted;
    }

    /** One requirement, such as "log ^1.4" or "log" for any version. */
    static Requirement parse(String text) {
        text = text.strip();
        int space = text.indexOf(' ');
        String name = space < 0 ? text : text.substring(0, space);
        String rest = space < 0 ? "" : text.substring(space + 1);
        if (!NAME.matcher(name).matches()) throw new IllegalArgumentException("not a package name: '" + name + "'");
        return new Requirement(name, rest.isBlank() ? Range.ANY : Range.parse(rest));
    }

    /** A list of requirements separated by commas, in the order written: "log ^1.4, json >=2.0.0 <3.0.0". */
    static List<Requirement> parseAll(String text) {
        List<Requirement> requirements = new ArrayList<>();
        Set<String> names = new HashSet<>();
        for (String part : text.split(",")) {
            if (part.isBlank()) continue;
            Requirement requirement = parse(part);
            if (!names.add(requirement.name)) throw new IllegalArgumentException(requirement.name + " is listed twice");
            requirements.add(requirement);
        }
        return requirements;
    }
}
