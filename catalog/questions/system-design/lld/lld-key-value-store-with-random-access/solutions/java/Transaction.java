import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Works on copies of the fields it touches, and puts them in the store only if every step worked. */
class Transaction {
    private final Store store;
    private final Map<String, Map<String, Field>> copies = new LinkedHashMap<>();

    Transaction(Store store) {
        this.store = store;
    }

    boolean run(List<List<String>> ops) {
        if (ops.isEmpty()) {
            return false;
        }
        for (List<String> op : ops) {
            if (!step(op)) {
                return false;
            }
        }
        commit();
        return true;
    }

    private boolean step(List<String> op) {
        if (op.size() == 5 && op.get(0).equals("write")) {
            Long position = WholeNumber.parse(op.get(3), true);
            Field field = position == null ? null : target(op.get(1), op.get(2));
            return field != null && field.write(position, op.get(4));
        }
        if (op.size() == 4 && op.get(0).equals("increment")) {
            Long delta = WholeNumber.parse(op.get(3), true);
            Field field = delta == null ? null : target(op.get(1), op.get(2));
            return field != null && field.increment(delta) >= 0;
        }
        return false;
    }

    private Field target(String key, String name) {
        Map<String, Field> ofKey = copies.computeIfAbsent(key, k -> new LinkedHashMap<>());
        Field copy = ofKey.get(name);
        if (copy == null) {
            Field original = store.field(key, name);
            if (original == null) {
                return null;
            }
            copy = original.copy();
            ofKey.put(name, copy);
        }
        return copy;
    }

    private void commit() {
        for (Map.Entry<String, Map<String, Field>> ofKey : copies.entrySet()) {
            for (Map.Entry<String, Field> copy : ofKey.getValue().entrySet()) {
                store.replace(ofKey.getKey(), copy.getKey(), copy.getValue());
            }
        }
    }
}
