class Solution {
    public int maxStudents(char[][] seats) {
        int m = seats.length, n = seats[0].length;
        int full = 1 << n;
        int[] good = new int[m];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (seats[r][c] == '.') good[r] |= 1 << c;
            }
        }
        // A row pattern has one bit for each student. It is usable only when no two students sit side by side:
        // move everyone one seat to the left, and nobody lands on a student.
        List<Integer> patterns = new ArrayList<>();
        for (int mask = 0; mask < full; mask++) {
            int moved = mask >> 1;
            int clash = mask & moved;
            if (clash == 0) patterns.add(mask);
        }
        // best[p] is the most students seated so far when the last row uses pattern p; -1 means unreachable.
        int[] best = new int[full];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int r = 0; r < m; r++) {
            int[] nxt = new int[full];
            Arrays.fill(nxt, -1);
            for (int cur : patterns) {
                int needsBroken = cur & ~good[r];
                if (needsBroken != 0) continue;
                int count = Integer.bitCount(cur);
                // The seats that must stay empty in the row in front: one to each side of every student.
                int blocked = (cur << 1) | (cur >> 1);
                List<Integer> allowed = new ArrayList<>();
                for (int prev : patterns) {
                    if (best[prev] >= 0 && (prev & blocked) == 0) allowed.add(prev);
                }
                int ahead = 0;
                for (int prev : allowed) ahead = Math.max(ahead, best[prev]);
                nxt[cur] = ahead + count;
            }
            best = nxt;
        }
        int answer = 0;
        for (int value : best) answer = Math.max(answer, value);
        return answer;
    }
}
