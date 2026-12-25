// The inner checker throws, as a test library would; a thin outer class turns each thrown error into its message.
import java.util.function.IntPredicate;

class Expect {
    private static class Checker {
        private final int val;

        Checker(int val) {
            this.val = val;
        }

        boolean toBe(int other) {
            if (val != other) throw new IllegalArgumentException("Not Equal");
            return true;
        }

        boolean notToBe(int other) {
            if (val == other) throw new IllegalArgumentException("Equal");
            return true;
        }
    }

    private final Checker checker;

    public Expect(int val) {
        this.checker = new Checker(val);
    }

    private String report(IntPredicate check, int other) {
        try {
            return check.test(other) ? "true" : "false";
        } catch (IllegalArgumentException e) {
            return e.getMessage();
        }
    }

    public String toBe(int other) {
        return report(checker::toBe, other);
    }

    public String notToBe(int other) {
        return report(checker::notToBe, other);
    }
}
