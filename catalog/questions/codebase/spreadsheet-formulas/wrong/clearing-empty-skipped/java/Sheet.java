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
        if (text.isEmpty() && !trees.containsKey(name)) {
            evaluated = 0;
            return;  // clearing an empty cell changes nothing
        }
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

    /** The cell that changed and every cell that reads it, directly or through others. */
    private Set<String> affected(String start) {
        Set<String> affected = new HashSet<>();
        affected.add(start);
        Deque<String> stack = new ArrayDeque<>();
        stack.push(start);
        while (!stack.isEmpty()) {
            for (String reader : readers.getOrDefault(stack.pop(), Set.of())) {
                if (affected.add(reader)) stack.push(reader);
            }
        }
        return affected;
    }

    /**
     * Works out the affected cells in order (Kahn's algorithm), counting only reads inside the affected set.
     * Cells outside the set keep their values, so they are ready already. A cell never released is on a loop
     * or reads one, and shows #CYCLE!.
     */
    private void update(String start) {
        Set<String> affected = affected(start);
        Map<String, Integer> waiting = new HashMap<>();
        Deque<String> ready = new ArrayDeque<>();
        for (String name : affected) {
            int count = 0;
            for (String read : reads.getOrDefault(name, Set.of())) {
                if (affected.contains(read)) count++;
            }
            waiting.put(name, count);
            if (count == 0) ready.push(name);
        }
        int done = 0;
        while (!ready.isEmpty()) {
            String name = ready.pop();
            done++;
            Expr tree = trees.get(name);
            if (tree == null) values.remove(name);
            else values.put(name, Evaluate.evaluate(tree, values::get));
            for (String reader : readers.getOrDefault(name, Set.of())) {
                Integer count = waiting.get(reader);
                if (count != null && count > 0) {
                    waiting.put(reader, count - 1);
                    if (count == 1) ready.push(reader);
                }
            }
        }
        if (done < affected.size()) {
            for (Map.Entry<String, Integer> entry : waiting.entrySet()) {
                if (entry.getValue() > 0) values.put(entry.getKey(), Values.CYCLE);
            }
        }
        evaluated = affected.size();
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
