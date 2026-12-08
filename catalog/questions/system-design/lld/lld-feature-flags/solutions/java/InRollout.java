/** Meets the users whose bucket for this flag is below the percent. */
class InRollout implements Condition {
    private final String flag;
    private final int percent;

    private InRollout(String flag, int percent) {
        this.flag = flag;
        this.percent = percent;
    }

    /** Null if the percent is not from 0 to 100. */
    static InRollout of(String flag, int percent) {
        return percent < 0 || percent > 100 ? null : new InRollout(flag, percent);
    }

    @Override
    public boolean test(Context context) {
        return !context.user.isEmpty() && Bucketer.bucket(flag, context.user) < percent;
    }
}
