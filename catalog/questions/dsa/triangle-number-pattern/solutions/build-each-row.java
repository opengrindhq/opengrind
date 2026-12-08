class Solution {
    public List<String> trianglePattern(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            String text = String.valueOf(i);
            StringBuilder row = new StringBuilder();
            for (int k = 0; k < i; k++) row.append(text);
            rows.add(row.toString());
        }
        return rows;
    }
}
