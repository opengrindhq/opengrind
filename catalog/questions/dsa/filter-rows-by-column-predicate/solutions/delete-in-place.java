class Solution {
    public List<List<String>> filterRows(List<List<String>> rows, int column, String op, String value) {
        int i = 0;
        while (i < rows.size()) {
            String cell = rows.get(i).get(column);
            boolean keep;
            if (op.equals("EQ")) keep = cell.equals(value);
            else if (op.equals("LT")) keep = cell.compareTo(value) < 0;
            else if (op.equals("GT")) keep = cell.compareTo(value) > 0;
            else keep = cell.contains(value);
            if (keep) {
                i++;
            } else {
                int moved = rows.size() - 1 - i;
                // Close the gap: every later row moves one place forward.
                for (int j = i; j < i + moved; j++) rows.set(j, rows.get(j + 1));
                rows.remove(rows.size() - 1);
            }
        }
        return rows;
    }
}
