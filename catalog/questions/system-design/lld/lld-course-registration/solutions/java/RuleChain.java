import java.util.List;

/** Runs the rules in order and answers with the first refusal, or null when the student may enrol. */
class RuleChain {
    private final List<Rule> rules;

    RuleChain(List<Rule> rules) {
        this.rules = rules;
    }

    String firstRefusal(Student student, Course course) {
        for (Rule rule : rules) {
            String refusal = rule.check(student, course);
            if (refusal != null) return refusal;
        }
        return null;
    }
}
