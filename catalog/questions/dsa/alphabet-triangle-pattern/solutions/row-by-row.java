class Solution {
    public List<String> alphabetTriangle(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            int start = i - 1;
            StringBuilder row = new StringBuilder();
            for (int k = 0; k < i; k++) {
                int position = start + k;
                row.append((char) ('A' + position));
            }
            rows.add(row.toString());
        }
        return rows;
    }
}
