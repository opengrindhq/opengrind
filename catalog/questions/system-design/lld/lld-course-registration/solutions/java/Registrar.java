import java.util.List;

/** The class the tests call. It only passes calls along to the registry. */
class Registrar {
    private final Registry registry = new Registry();

    public Registrar() {
    }

    public boolean addCourse(String code, int seats) {
        return registry.addCourse(code, seats);
    }

    public String enrol(String student, String code) {
        return registry.enrol(student, code);
    }

    public int seatsLeft(String code) {
        return registry.seatsLeft(code);
    }

    public List<String> roster(String code) {
        return registry.roster(code);
    }

    public List<String> enrolledIn(String student) {
        return registry.enrolledIn(student);
    }

    public boolean setSlot(String code, int day, int start, int end) {
        return registry.setSlot(code, day, start, end);
    }

    public boolean addPrerequisite(String code, String required) {
        return registry.addPrerequisite(code, required);
    }

    public boolean complete(String student, String code) {
        return registry.complete(student, code);
    }

    public String joinWaitlist(String student, String code) {
        return registry.joinWaitlist(student, code);
    }

    public boolean drop(String student, String code) {
        return registry.drop(student, code);
    }

    public List<String> waitlist(String code) {
        return registry.waitlist(code);
    }

    public boolean setCredits(String code, int credits) {
        return registry.setCredits(code, credits);
    }

    public void setCreditCap(int cap) {
        registry.setCreditCap(cap);
    }
}
