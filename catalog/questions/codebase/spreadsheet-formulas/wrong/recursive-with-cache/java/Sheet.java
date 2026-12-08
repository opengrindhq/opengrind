import java.util.ArrayDeque;
import java.util.Deque;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

/**
 * The sheet: what was typed into each cell, and what each cell shows.
 *
 * A change works out only the cell that changed and the cells that read it, directly or through other cells,
 * each once and after everything it reads. Nothing here recurses, so a chain of any length fits.
 */
public class Sheet {
    private final Map<String, String> entries = new HashMap<>();       // name -> the text as typed
    private final Map<String, Expr> trees = new HashMap<>();           // name -> its parsed tree
    private final Map<String, Value> values = new HashMap<>();         // name -> its value, as of the last change
    private final Map<String, Set<String>> reads = new HashMap<>();    // name -> the cells its formula reads
    private final Map<String, Set<String>> readers = new HashMap<>();  // name -> the cells whose formulas read it
    private int evaluated = 0;

    /** Types text into a cell. A formula starts with =; an empty text clears the cell. */
    public void set(String cell, String text) {
        String name = cell.strip().toUpperCase();
        if (Addresses.parse(name) == null) return;
        text = text.strip();
        Set<String> old = reads.remove(name);
        if (old != null) {
            for (String read : old) {
                Set<String> of = readers.get(read);
                of.remove(name);
                if (of.isEmpty()) readers.remove(read);
            }
        }
        if (!text.isEmpty()) {
            Expr tree = readEntry(text);
            entries.put(name, text);
            trees.put(name, tree);
            Set<String> now = Parser.cellsRead(tree);
            if (!now.isEmpty()) {
                reads.put(name, now);
                for (String read : now) readers.computeIfAbsent(read, k -> new HashSet<>()).add(name);
            }
        } else {
            entries.remove(name);
            trees.remove(name);
        }
        update(name);
    }

    /** What the cell shows. It works nothing out. */
    public String get(String cell) {
        return Values.show(values.get(cell.strip().toUpperCase()));
    }

    /** How many cells the last change worked out. */
    public int evaluated() {
        return evaluated;
    }

    /** Forgets the values of the changed cell and its readers, then works each one out again, reads first. */
    private void update(String start) {
        Set<String> affected = new HashSet<>();
        mark(start, affected);
        for (String name : affected) values.remove(name);
        Set<String> inProgress = new HashSet<>();
        for (String name : affected) valueOf(name, inProgress);
        evaluated = affected.size();
    }

    private void mark(String name, Set<String> affected) {
        affected.add(name);
        for (String reader : readers.getOrDefault(name, Set.of())) {
            if (!affected.contains(reader)) mark(reader, affected);
        }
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
