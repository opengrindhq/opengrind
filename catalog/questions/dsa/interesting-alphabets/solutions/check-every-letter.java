class Solution {
    public List<String> letterRows(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            StringBuilder row = new StringBuilder();
            for (int j = 0; j < n; j++) {
                char letter = (char) ('A' + j);
                int back = n - j;
                if (back <= i) row.append(letter);
            }
            rows.add(row.toString());
        }
        return rows;
    }
}
