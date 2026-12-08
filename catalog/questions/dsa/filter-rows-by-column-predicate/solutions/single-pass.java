class Solution {
    public List<List<String>> filterRows(List<List<String>> rows, int column, String op, String value) {
        List<List<String>> result = new ArrayList<>();
        for (List<String> row : rows) {
            String cell = row.get(column);
            boolean keep;
            if (op.equals("EQ")) keep = cell.equals(value);
            else if (op.equals("LT")) keep = cell.compareTo(value) < 0;
            else if (op.equals("GT")) keep = cell.compareTo(value) > 0;
            else keep = cell.contains(value);
            if (keep) result.add(row);
        }
        return result;
    }
}
