/** Refuses a course that meets at the same time as one the student is enrolled in. */
class NoClash implements Rule {
    public String check(Student student, Course course) {
        for (Course other : student.enrolled) {
            if (other.slot != null && course.slot != null && other.slot.clashes(course.slot)) return "clash";
        }
        return null;
    }
}
