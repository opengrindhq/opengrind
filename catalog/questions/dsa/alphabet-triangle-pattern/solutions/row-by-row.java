class Solution {
    public List<String> alphabetTriangle(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            StringBuilder row = new StringBuilder();
            for (int k = 0; k < i; k++) {
                row.append((char) ('A' + (i - 1) + k));
            }
            rows.add(row.toString());
        }
        return rows;
    }
}
