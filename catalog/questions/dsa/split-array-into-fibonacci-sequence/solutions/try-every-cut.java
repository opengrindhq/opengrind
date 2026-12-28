class Solution {
    // Moves to the next way to cut, like adding 1 to a binary number whose first digit is cuts[0].
    private void nextCuts(boolean[] cuts) {
        int gap = 0;
        while (cuts[gap]) cuts[gap++] = false;
        cuts[gap] = true;
    }

    public int[] splitIntoFibonacci(String num) {
        final long LIMIT = 2147483648L;  // 2^31
        int n = num.length();
        // Every way to place cuts in the n - 1 gaps between the digits, checked one at a time.
        // The extra place at the end becomes true once every way has been tried.
        boolean[] cuts = new boolean[n];
        for (; !cuts[n - 1]; nextCuts(cuts)) {
            List<String> pieces = new ArrayList<>();
            int start = 0;
            for (int gap = 0; gap < n - 1; gap++) {
                if (cuts[gap]) {
                    pieces.add(num.substring(start, gap + 1));
                    start = gap + 1;
                }
            }
            pieces.add(num.substring(start));
            List<Long> values = new ArrayList<>();
            for (String piece : pieces) {
                boolean leadingZero = piece.length() > 1 && piece.charAt(0) == '0';
                // More than 10 digits is always 2^31 or more.
                if (leadingZero || piece.length() > 10 || Long.parseLong(piece) >= LIMIT) break;
                values.add(Long.parseLong(piece));
            }
            if (values.size() < pieces.size()) continue;
            boolean isChain = values.size() >= 3;
            for (int i = 2; i < values.size(); i++) {
                long x = values.get(i - 2), y = values.get(i - 1);
                long nxt = x + y;
                if (values.get(i) != nxt) {
                    isChain = false;
                    break;
                }
            }
            if (isChain) {
                int[] out = new int[values.size()];
                for (int t = 0; t < out.length; t++) {
                    out[t] = (int) (long) values.get(t);
                }
                return out;
            }
        }
        return new int[0];
    }
}
