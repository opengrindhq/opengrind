class Solution {
    public String squarePattern(int n) {
        String digit = String.valueOf(n);
        StringBuilder sb = new StringBuilder();
        for (int r = 0; r < n; r++) {
            if (r > 0) sb.append('\n');
            for (int c = 0; c < n; c++) sb.append(digit);
        }
        return sb.toString();
    }
}
