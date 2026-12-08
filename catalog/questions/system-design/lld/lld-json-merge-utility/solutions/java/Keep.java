/** The base value stays, whole. */
class Keep implements MergeRule {
    @Override
    public Value combine(Value base, Value update, Merger merger, String path) {
        return base;
    }
}
