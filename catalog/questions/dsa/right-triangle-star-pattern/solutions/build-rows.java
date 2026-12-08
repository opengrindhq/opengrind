class Solution {
    public List<String> starTriangle(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            StringBuilder row = new StringBuilder();
            for (int j = 0; j < i; j++) {
                row.append('*');
            }
            rows.add(row.toString());
        }
        return rows;
    }
}
