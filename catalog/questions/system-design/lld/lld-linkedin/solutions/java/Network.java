import java.util.List;

/** The class the tests call. It only passes calls along to the community. */
class Network {
    private final Community community = new Community();

    public Network() {
    }

    public boolean join(String member) {
        return community.join(member);
    }

    public boolean sendRequest(String sender, String receiver) {
        return community.sendRequest(sender, receiver);
    }

    public List<String> pending(String member) {
        return community.pending(member);
    }

    public boolean accept(String member, String sender) {
        return community.accept(member, sender);
    }

    public boolean decline(String member, String sender) {
        return community.decline(member, sender);
    }

    public boolean areConnected(String first, String second) {
        return community.areConnected(first, second);
    }

    public List<String> connections(String member) {
        return community.connections(member);
    }

    public boolean disconnect(String first, String second) {
        return community.disconnect(first, second);
    }

    public boolean addSkill(String member, String skill) {
        return community.addSkill(member, skill);
    }

    public List<String> skills(String member) {
        return community.skills(member);
    }

    public boolean removeSkill(String member, String skill) {
        return community.removeSkill(member, skill);
    }

    public boolean endorse(String endorser, String member, String skill) {
        return community.endorse(endorser, member, skill);
    }

    public int endorsementCount(String member, String skill) {
        return community.endorsementCount(member, skill);
    }

    public List<String> endorsers(String member, String skill) {
        return community.endorsers(member, skill);
    }

    public boolean setVisibility(String member, String level) {
        return community.setVisibility(member, level);
    }

    public boolean canView(String viewer, String member) {
        return community.canView(viewer, member);
    }

    public List<String> visibleSkills(String viewer, String member) {
        return community.visibleSkills(viewer, member);
    }
}
