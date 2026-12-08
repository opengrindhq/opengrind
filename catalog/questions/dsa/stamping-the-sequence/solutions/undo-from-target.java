class Solution {
    public int[] movesToStamp(String stamp, String target) {
        int m = stamp.length(), n = target.length(), last = n - m;
        char[] board = target.toCharArray();
        // matches[s]: how many spots of the window at s already fit the stamp or are question marks.
        int[] matches = new int[last + 1];
        ArrayDeque<Integer> ready = new ArrayDeque<>();
        for (int s = 0; s <= last; s++) {
            for (int j = 0; j < m; j++) {
                if (board[s + j] == stamp.charAt(j)) matches[s]++;
            }
            if (matches[s] == m) ready.add(s);
        }
        List<Integer> undone = new ArrayList<>();
        while (!ready.isEmpty()) {
            int s = ready.poll();
            boolean blank = true;
            for (int p = s; p < s + m; p++) {
                if (board[p] != '?') blank = false;
            }
            if (blank) continue;
            undone.add(s);
            for (int p = s; p < s + m; p++) {
                char letter = board[p];
                if (letter == '?') continue;
                board[p] = '?';
                for (int t = Math.max(0, p - m + 1); t <= Math.min(p, last); t++) {
                    if (letter != stamp.charAt(p - t)) {
                        matches[t]++;
                        if (matches[t] == m) ready.add(t);
                    }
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
