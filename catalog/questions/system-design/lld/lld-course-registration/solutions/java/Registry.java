import java.util.ArrayList;
import java.util.Collections;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns the courses and students and runs every enrolment, so each rule is checked in one place. */
class Registry {
    private final Map<String, Course> courses = new LinkedHashMap<>();
    private final Map<String, Student> students = new LinkedHashMap<>();
    private final CreditCap creditCap = new CreditCap();
    private final RuleChain rules = new RuleChain(List.of(new Prerequisites(), new NoClash(), creditCap));

    boolean addCourse(String code, int seats) {
        if (code.isEmpty() || seats < 1 || courses.containsKey(code)) return false;
        courses.put(code, new Course(code, seats));
        return true;
    }

    boolean setSlot(String code, int day, int start, int end) {
        Course course = courses.get(code);
        if (course == null || day < 1 || day > 5 || start < 0 || start >= end || end > 1440) return false;
        course.slot = new Slot(day, start, end);
        return true;
    }

    boolean addPrerequisite(String code, String required) {
        Course course = courses.get(code);
        if (course == null || !courses.containsKey(required) || code.equals(required) || course.prerequisites.contains(required)) {
            return false;
        }
        course.prerequisites.add(required);
        return true;
    }

    boolean setCredits(String code, int credits) {
        Course course = courses.get(code);
        if (course == null || credits < 1 || credits > 12) return false;
        course.credits = credits;
        return true;
    }

    void setCreditCap(int cap) {
        creditCap.setCap(cap);
    }

    boolean complete(String student, String code) {
        if (student.isEmpty() || !courses.containsKey(code)) return false;
        return studentOf(student).completed.add(code);
    }

    String enrol(String name, String code) {
        if (name.isEmpty()) return "invalid-student";
        Course course = courses.get(code);
        if (course == null) return "unknown-course";
        Student student = studentOf(name);
        if (student.enrolled.contains(course)) return "already-enrolled";
        String refusal = rules.firstRefusal(student, course);
        if (refusal != null) return refusal;
        if (course.isFull()) return "full";
        seat(student, course);
        return "enrolled";
    }

    String joinWaitlist(String name, String code) {
        if (name.isEmpty()) return "invalid-student";
        Course course = courses.get(code);
        if (course == null) return "unknown-course";
        Student student = studentOf(name);
        if (student.enrolled.contains(course)) return "already-enrolled";
        if (course.waiting.contains(student)) return "already-waiting";
        String refusal = rules.firstRefusal(student, course);
        if (refusal != null) return refusal;
        if (!course.isFull()) return "not-full";
        course.waiting.add(student);
        return "waitlisted";
    }

    boolean drop(String name, String code) {
        Course course = courses.get(code);
        Student student = students.get(name);
        if (course == null || student == null) return false;
        if (student.enrolled.remove(course)) {
            course.roster.remove(student);
            fillSeats(course);
            return true;
        }
        return course.waiting.remove(student);
    }

    int seatsLeft(String code) {
        Course course = courses.get(code);
        return course == null ? -1 : course.seatsLeft();
    }

    List<String> roster(String code) {
        Course course = courses.get(code);
        return course == null ? new ArrayList<>() : names(course.roster);
    }

    List<String> waitlist(String code) {
        Course course = courses.get(code);
        return course == null ? new ArrayList<>() : names(course.waiting);
    }

    List<String> enrolledIn(String name) {
        Student student = students.get(name);
        List<String> codes = new ArrayList<>();
        if (student != null) {
            for (Course course : student.enrolled) codes.add(course.code);
        }
        Collections.sort(codes);
        return codes;
    }

    private Student studentOf(String name) {
        return students.computeIfAbsent(name, n -> new Student(n));
    }

    private void seat(Student student, Course course) {
        course.roster.add(student);
        student.enrolled.add(course);
        course.waiting.remove(student);
    }

    private void fillSeats(Course course) {
        for (Student waiting : new ArrayList<>(course.waiting)) {
            if (course.isFull()) break;
            if (rules.firstRefusal(waiting, course) == null) seat(waiting, course);
        }
    }

    private static List<String> names(List<Student> list) {
        List<String> out = new ArrayList<>();
        for (Student student : list) out.add(student.name);
        return out;
    }
}
