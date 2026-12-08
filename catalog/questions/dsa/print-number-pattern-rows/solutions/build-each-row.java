class Solution {
    public List<String> printPattern(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            char[] row = new char[i];
            Arrays.fill(row, '2');
            row[0] = '1';
            row[i - 1] = '1';
            rows.add(new String(row));
        }
        return rows;
    }
}
