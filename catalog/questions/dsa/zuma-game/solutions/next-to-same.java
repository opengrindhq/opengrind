class Solution {
    private static final int IMPOSSIBLE = 1000000;
    private final Map<String, Integer> memo = new HashMap<>();

    private static String collapse(String row) {
        boolean removed = true;
        while (removed) {
            removed = false;
            int i = 0;
            while (i < row.length()) {
                int j = i;
                while (j < row.length() && row.charAt(j) == row.charAt(i)) j++;
                if (j - i >= 3) {
                    row = row.substring(0, i) + row.substring(j);
                    removed = true;
                    break;
                }
                i = j;
            }
        }
        return row;
    }

    private int solve(String row, String rest) {
        if (row.isEmpty()) return 0;
        if (rest.isEmpty()) return IMPOSSIBLE;
        String key = row + "|" + rest;
        Integer cached = memo.get(key);
        if (cached != null) return cached;
        int best = IMPOSSIBLE;
        for (int k = 0; k < rest.length(); k++) {
            if (k > 0 && rest.charAt(k) == rest.charAt(k - 1)) continue;
            char ball = rest.charAt(k);
            String left = rest.substring(0, k) + rest.substring(k + 1);
            for (int pos = 0; pos <= row.length(); pos++) {
                boolean touches = (pos > 0 && row.charAt(pos - 1) == ball)
                        || (pos < row.length() && row.charAt(pos) == ball);
                boolean splitsPair = pos > 0 && pos < row.length() && row.charAt(pos - 1) == row.charAt(pos);
                if (!touches && !splitsPair) continue;
                String next = collapse(row.substring(0, pos) + ball + row.substring(pos));
                best = Math.min(best, 1 + solve(next, left));
            }
        }
        memo.put(key, best);
        return best;
    }

    public int findMinStep(String board, String hand) {
        char[] sorted = hand.toCharArray();
        Arrays.sort(sorted);
        int result = solve(collapse(board), new String(sorted));
        return result >= IMPOSSIBLE ? -1 : result;
    }
}
