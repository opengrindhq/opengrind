import java.util.ArrayList;
import java.util.List;

/** A member's skills, in the order they were added, and the endorsements of them. */
class Profile {
    final List<String> skills = new ArrayList<>();
    final Endorsements endorsements = new Endorsements();

    boolean addSkill(String skill) {
        if (skill.isEmpty() || skills.contains(skill)) {
            return false;
        }
        skills.add(skill);
        return true;
    }

    boolean removeSkill(String skill) {
        if (!skills.remove(skill)) {
            return false;
        }
        endorsements.clear(skill);
        return true;
    }

    boolean hasSkill(String skill) {
        return skills.contains(skill);
    }
}
