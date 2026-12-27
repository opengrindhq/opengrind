class Solution {
    public int[] movesToStamp(String stamp, String target) {
        int m = stamp.length(), n = target.length();
        int starts = n - m + 1; // how many places the stamp can go
        List<Integer> undone = new ArrayList<>();
        char[] board = target.toCharArray();
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int s = 0; s < starts; s++) {
                // A question mark fits any letter of the stamp.
                boolean fits = true, blank = true;
                for (int j = 0; j < m; j++) {
                    char c = board[s + j];
                    if (c == '?') continue;
                    blank = false;
                    if (c != stamp.charAt(j)) {
                        fits = false;
                        break;
                    }
                }
                if (fits && !blank) {
                    undone.add(s);
                    Arrays.fill(board, s, s + m, '?');
                    changed = true;
                }
            }
        }
        for (char c : board) {
            if (c != '?') return new int[0];
        }
        int[] result = new int[undone.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = undone.get(undone.size() - 1 - i);
        }
        return result;
    }
}
