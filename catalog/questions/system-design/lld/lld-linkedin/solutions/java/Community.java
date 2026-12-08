import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Owns the members and decides every rule, so each one is written once. */
class Community {
    private final Map<String, Member> members = new HashMap<>();
    private final Relationships relationships = new Relationships();

    boolean join(String name) {
        if (name.isEmpty() || members.containsKey(name)) {
            return false;
        }
        members.put(name, new Member(name));
        return true;
    }

    boolean sendRequest(String sender, String receiver) {
        if (!members.containsKey(sender) || !members.containsKey(receiver) || sender.equals(receiver)) {
            return false;
        }
        if (relationships.connected(sender, receiver) || relationships.isWaiting(sender, receiver)) {
            return false;
        }
        relationships.request(sender, receiver);
        return true;
    }

    List<String> pending(String name) {
        return relationships.pendingFor(name);
    }

    boolean accept(String name, String sender) {
        if (!relationships.take(name, sender)) {
            return false;
        }
        relationships.connect(name, sender);
        return true;
    }

    boolean decline(String name, String sender) {
        return relationships.take(name, sender);
    }

    boolean areConnected(String first, String second) {
        return relationships.connected(first, second);
    }

    List<String> connections(String name) {
        return relationships.friendsOf(name);
    }

    boolean disconnect(String first, String second) {
        return relationships.disconnect(first, second);
    }

    boolean addSkill(String name, String skill) {
        Member member = members.get(name);
        return member != null && member.profile.addSkill(skill);
    }

    List<String> skills(String name) {
        Member member = members.get(name);
        if (member == null) {
            return new ArrayList<>();
        }
        return new ArrayList<>(member.profile.skills);
    }

    boolean removeSkill(String name, String skill) {
        Member member = members.get(name);
        return member != null && member.profile.removeSkill(skill);
    }

    boolean endorse(String endorser, String name, String skill) {
        Member owner = members.get(name);
        if (owner == null || !members.containsKey(endorser) || endorser.equals(name)) {
            return false;
        }
        if (!relationships.connected(endorser, name) || !owner.profile.hasSkill(skill)) {
            return false;
        }
        return owner.profile.endorsements.add(skill, endorser);
    }

    int endorsementCount(String name, String skill) {
        Member member = members.get(name);
        return member == null ? 0 : member.profile.endorsements.count(skill);
    }

    List<String> endorsers(String name, String skill) {
        Member member = members.get(name);
        if (member == null) {
            return new ArrayList<>();
        }
        return member.profile.endorsements.endorsers(skill);
    }

    boolean setVisibility(String name, String level) {
        Member member = members.get(name);
        Visibility rule = Visibility.named(level);
        if (member == null || rule == null) {
            return false;
        }
        member.visibility = rule;
        return true;
    }

    boolean canView(String viewer, String name) {
        Member owner = members.get(name);
        if (owner == null || !members.containsKey(viewer)) {
            return false;
        }
        if (viewer.equals(name)) {
            return true;
        }
        return owner.visibility.allows(viewer, name, relationships);
    }

    List<String> visibleSkills(String viewer, String name) {
        if (!canView(viewer, name)) {
            return new ArrayList<>();
        }
        return skills(name);
    }
}
