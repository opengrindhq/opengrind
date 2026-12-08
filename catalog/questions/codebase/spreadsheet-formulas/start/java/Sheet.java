import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.Set;

/** The sheet: what was typed into each cell, and what each cell shows. */
public class Sheet {
    private final Map<String, String> entries = new HashMap<>();    // name -> the text as typed
    private final Map<String, Expr> trees = new LinkedHashMap<>();  // name -> its parsed tree
    private Map<String, Value> values = new HashMap<>();            // name -> its value, as of the last change

    /** Types text into a cell. A formula starts with =; an empty text clears the cell. */
    public void set(String cell, String text) {
        String name = cell.strip().toUpperCase();
        if (Addresses.parse(name) == null) return;
        text = text.strip();
        if (!text.isEmpty()) {
            entries.put(name, text);
            trees.put(name, readEntry(text));
        } else {
            entries.remove(name);
            trees.remove(name);
        }
        recalculate();
    }

    /** What the cell shows. */
    public String get(String cell) {
        return Values.show(values.get(cell.strip().toUpperCase()));
    }

    /** Works out every cell again, each one after the cells it reads. */
    private void recalculate() {
        values = new HashMap<>();
        Set<String> inProgress = new HashSet<>();
        for (String name : trees.keySet()) valueOf(name, inProgress);
    }

    private Value valueOf(String name, Set<String> inProgress) {
        Value known = values.get(name);
        if (known != null) return known;
        Expr tree = trees.get(name);
        if (tree == null) return null;
        if (inProgress.contains(name)) return Values.CYCLE;
        inProgress.add(name);
        Value value = Evaluate.evaluate(tree, other -> valueOf(other, inProgress));
        inProgress.remove(name);
        values.put(name, value);
        return value;
    }

    /** The tree for what was typed: a formula, a plain number, or #ERROR! for anything else. */
    static Expr readEntry(String text) {
        if (text.startsWith("=")) {
            try {
                return Parser.parse(text.substring(1));
            } catch (FormulaException e) {
                return new ErrorExpr(Values.BAD);
            }
        }
        Double number = Values.parseNumber(text);
        return number == null ? new ErrorExpr(Values.BAD) : new NumberExpr(number);
    }
}
