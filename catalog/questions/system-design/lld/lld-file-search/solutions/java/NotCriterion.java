/** Matches when the criterion inside does not. */
class NotCriterion implements Criterion {
    private final Criterion inner;

    NotCriterion(Criterion inner) {
        this.inner = inner;
    }

    @Override
    public boolean matches(FileEntry file) {
        return !inner.matches(file);
    }
}
