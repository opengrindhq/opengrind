/** Matches when both criteria match. */
class AndCriterion implements Criterion {
    private final Criterion first;
    private final Criterion second;

    AndCriterion(Criterion first, Criterion second) {
        this.first = first;
        this.second = second;
    }

    @Override
    public boolean matches(FileEntry file) {
        return first.matches(file) && second.matches(file);
    }
}
