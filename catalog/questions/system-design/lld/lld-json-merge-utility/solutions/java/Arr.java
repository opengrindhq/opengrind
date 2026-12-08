import java.util.ArrayList;
import java.util.List;

/** A JSON array. */
class Arr implements Value {
    final List<Value> items = new ArrayList<>();

    @Override
    public Arr copy() {
        Arr made = new Arr();
        for (Value item : items) {
            made.items.add(item.copy());
        }
        return made;
    }

    @Override
    public String render() {
        StringBuilder out = new StringBuilder("[");
        for (Value item : items) {
            if (out.length() > 1) {
                out.append(',');
            }
            out.append(item.render());
        }
        return out.append(']').toString();
    }
}
