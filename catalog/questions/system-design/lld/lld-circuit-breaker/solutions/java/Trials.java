/** Counts the trial calls let through while half-open. */
class Trials {
    int limit = 1;
    int started = 0;
    int passed = 0;

    void reset() {
        started = 0;
        passed = 0;
    }

    boolean tryStart() {
        if (started >= limit) return false;
        started++;
        return true;
    }

    boolean succeed() {
        passed++;
        return enough();
    }

    boolean enough() {
        return passed >= limit;
    }
}
