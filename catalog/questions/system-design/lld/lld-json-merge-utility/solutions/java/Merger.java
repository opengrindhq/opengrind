import java.util.Map;

/** Builds the merged copy of two objects, asking the rules how to combine each pair of values. */
class Merger {
    private final Rules rules;

    Merger(Rules rules) {
        this.rules = rules;
    }

    Obj merge(Obj base, Obj update) {
        return mergeObjects("", base, update);
    }

    Obj mergeObjects(String path, Obj base, Obj update) {
        Obj result = base.copy();
        for (Map.Entry<String, Value> e : update.fields.entrySet()) {
            String child = PathText.join(path, e.getKey());
            Value mine = result.fields.get(e.getKey());
            if (mine == null) {
                result.fields.put(e.getKey(), e.getValue().copy());
            } else {
                result.fields.put(e.getKey(), rules.ruleFor(child).combine(mine, e.getValue(), this, child));
            }
        }
        return result;
    }
}
