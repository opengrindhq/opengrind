/** The update wins, except that two objects are merged key by key. */
class Overwrite implements MergeRule {
    @Override
    public Value combine(Value base, Value update, Merger merger, String path) {
        if (base instanceof Obj && update instanceof Obj) {
            return merger.mergeObjects(path, (Obj) base, (Obj) update);
        }
        return update.copy();
    }
}
