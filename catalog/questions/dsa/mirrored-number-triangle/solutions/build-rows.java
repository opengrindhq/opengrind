class Solution {
    public List<String> pattern(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            StringBuilder sb = new StringBuilder();
            for (int s = 0; s < n - i; s++) sb.append(' ');
            for (int d = 1; d <= i; d++) sb.append(d);
            for (int d = i - 1; d >= 1; d--) sb.append(d);
            rows.add(sb.toString());
        }
        return rows;
    }
}
