/** Refuses a student who has not completed every course the course needs. */
class Prerequisites implements Rule {
    public String check(Student student, Course course) {
        for (String required : course.prerequisites) {
            if (!student.completed.contains(required)) return "missing-prerequisite";
        }
        return null;
    }
}
