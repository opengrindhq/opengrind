import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Excel {
    private final Map<String, Long> plain = new HashMap<>();            // cell name -> number typed in
    private final Map<String, List<String>> formulas = new HashMap<>(); // cell name -> cells it names, one entry per time each is named

    private long valueOf(String cell, Map<String, Long> memo) {
        if (memo.containsKey(cell)) {
            long seen = memo.get(cell);
            return seen;
        }
        if (formulas.containsKey(cell)) {
            List<Long> parts = new ArrayList<>();
            for (String name : formulas.get(cell)) parts.add(valueOf(name, memo));
            memo.put(cell, parts.stream().mapToLong(Long::longValue).sum());
        } else {
            memo.put(cell, plain.getOrDefault(cell, 0L));
        }
        return memo.get(cell);
    }

    public Excel(int height, char width) {}

    public void set(int row, char column, long val) {
        String cell = "" + column + row;
        formulas.remove(cell);
        plain.put(cell, val);
    }

    public long get(int row, char column) {
        return valueOf("" + column + row, new HashMap<>());
    }

    public long sum(int row, char column, String[] numbers) {
        List<String> named = new ArrayList<>();
        for (String item : numbers) {
            if (item.contains(":")) {
                String[] ends = item.split(":");
                String first = ends[0], last = ends[1];
                for (int r = Integer.parseInt(first.substring(1)); r <= Integer.parseInt(last.substring(1)); r++)
                    for (char c = first.charAt(0); c <= last.charAt(0); c++) named.add("" + c + r);
            } else {
                named.add(item);
            }
        }
        String cell = "" + column + row;
        plain.remove(cell);
        formulas.put(cell, named);
        return valueOf(cell, new HashMap<>());
    }
}
