class Solution {
    public String largestOddNumber(String num) {
        String best = "";
        int n = num.length();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j <= n; j++) {
                String piece = num.substring(i, j);
                if ((piece.charAt(piece.length() - 1) - '0') % 2 == 0) continue;
                String value = strip(piece);
                String bestValue = strip(best);
                boolean larger = value.length() != bestValue.length()
                    ? value.length() > bestValue.length()
                    : value.compareTo(bestValue) > 0;
                if (larger) best = piece;
            }
        }
        return best;
    }

    // The piece without its leading zeros, so longer means larger.
    private String strip(String piece) {
        int start = 0;
        while (start < piece.length() && piece.charAt(start) == '0') start++;
        return piece.substring(start);
    }
}
