/** Told about every change of state, after it happens. */
interface StateListener {
    void changed(long at, String before, String after);
}
