import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Who endorsed which skill. Kept apart from the skills, so each can change alone. */
class Endorsements {
    private final Map<String, List<String>> bySkill = new HashMap<>();

    boolean add(String skill, String endorser) {
        List<String> names = bySkill.computeIfAbsent(skill, k -> new ArrayList<>());
        if (names.contains(endorser)) {
            return false;
        }
        names.add(endorser);
        return true;
    }

    int count(String skill) {
        List<String> names = bySkill.get(skill);
        return names == null ? 0 : names.size();
    }

    List<String> endorsers(String skill) {
        List<String> names = bySkill.get(skill);
        List<String> copy = names == null ? new ArrayList<String>() : new ArrayList<String>(names);
        Collections.sort(copy);
        return copy;
    }

    void clear(String skill) {
        bySkill.remove(skill);
    }
}
