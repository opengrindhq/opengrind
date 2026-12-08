class Solution {
    public List<String> letterRows(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            StringBuilder row = new StringBuilder();
            for (int j = n - i; j < n; j++) row.append((char) ('A' + j));
            rows.add(row.toString());
        }
        return rows;
    }
}
