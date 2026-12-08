interface Rule {
    /** The refusal word, or null when this rule lets the student take the course. */
    String check(Student student, Course course);
}
