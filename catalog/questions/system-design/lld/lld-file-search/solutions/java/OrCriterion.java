/** Matches when either criterion matches. */
class OrCriterion implements Criterion {
    private final Criterion first;
    private final Criterion second;

    OrCriterion(Criterion first, Criterion second) {
        this.first = first;
        this.second = second;
    }

    @Override
    public boolean matches(FileEntry file) {
        return first.matches(file) || second.matches(file);
    }
}
