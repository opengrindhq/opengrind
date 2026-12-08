/** Says whether a finished call counts as a failure. */
class FailureCheck {
    long slowLimit = 0;

    boolean failed(Call call, long at, boolean ok) {
        return !ok || (slowLimit > 0 && at - call.startedAt > slowLimit);
    }
}
