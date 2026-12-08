/** Refuses a course that would take the student past the cap. A cap of 0 means no cap. */
class CreditCap implements Rule {
    private int cap = 0;

    void setCap(int cap) {
        this.cap = cap >= 1 ? cap : 0;
    }

    public String check(Student student, Course course) {
        if (cap > 0 && student.creditLoad() + course.credits > cap) return "credit-cap";
        return null;
    }
}
