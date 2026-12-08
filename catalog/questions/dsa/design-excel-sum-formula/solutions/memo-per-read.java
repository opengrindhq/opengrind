import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Excel {
    // Cells are keyed as row * 32 + column. A plain cell holds a number; a formula holds the cells it names,
    // one entry for each time a cell is named.
    private final Map<Integer, Long> plain = new HashMap<>();
    private final Map<Integer, List<Integer>> formulas = new HashMap<>();

    private static int key(int row, int column) {
        return row * 32 + column;
    }

    private static int keyOf(String name) {
        return key(Integer.parseInt(name.substring(1)), name.charAt(0) - 'A' + 1);
    }

    private long valueOf(int cell, Map<Integer, Long> memo) {
        Long seen = memo.get(cell);
        if (seen != null) return seen;
        long total = 0;
        if (formulas.containsKey(cell)) {
            for (int c : formulas.get(cell)) total += valueOf(c, memo);
        } else if (plain.containsKey(cell)) {
            total = plain.get(cell);
        }
        memo.put(cell, total);
        return total;
    }

    public Excel(int height, char width) {}

    public void set(int row, char column, long val) {
        int cell = key(row, column - 'A' + 1);
        formulas.remove(cell);
        plain.put(cell, val);
    }

    public long get(int row, char column) {
        return valueOf(key(row, column - 'A' + 1), new HashMap<>());
    }

    public long sum(int row, char column, String[] numbers) {
        List<Integer> named = new ArrayList<>();
        for (String item : numbers) {
            int colon = item.indexOf(':');
            if (colon < 0) {
                named.add(keyOf(item));
            } else {
                String a = item.substring(0, colon);
                String b = item.substring(colon + 1);
                int r1 = Integer.parseInt(a.substring(1)), c1 = a.charAt(0) - 'A' + 1;
                int r2 = Integer.parseInt(b.substring(1)), c2 = b.charAt(0) - 'A' + 1;
                for (int r = r1; r <= r2; r++)
                    for (int c = c1; c <= c2; c++) named.add(key(r, c));
            }
        }
        int cell = key(row, column - 'A' + 1);
        plain.remove(cell);
        formulas.put(cell, named);
        return valueOf(cell, new HashMap<>());
    }
}
