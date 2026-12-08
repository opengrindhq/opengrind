/** Joins two lists, base first, and leaves anything else to another rule. */
class Append implements MergeRule {
    private final MergeRule otherwise;

    Append(MergeRule otherwise) {
        this.otherwise = otherwise;
    }

    @Override
    public Value combine(Value base, Value update, Merger merger, String path) {
        if (base instanceof Arr && update instanceof Arr) {
            Arr joined = ((Arr) base).copy();
            for (Value item : ((Arr) update).items) {
                joined.items.add(item.copy());
            }
            return joined;
        }
        return otherwise.combine(base, update, merger, path);
    }
}
