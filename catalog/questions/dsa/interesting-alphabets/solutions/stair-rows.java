class Solution {
    public List<String> letterRows(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            int first = n - i;
            StringBuilder row = new StringBuilder();
            for (int j = first; j < n; j++) {
                char letter = (char) ('A' + j);
                row.append(letter);
            }
            rows.add(row.toString());
        }
        return rows;
    }
}
