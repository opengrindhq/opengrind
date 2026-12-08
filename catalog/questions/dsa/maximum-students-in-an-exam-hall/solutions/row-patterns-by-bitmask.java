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
        int[] patterns = new int[full];
        int count = 0;
        for (int mask = 0; mask < full; mask++) {
            if ((mask & (mask >> 1)) == 0) patterns[count++] = mask;
        }
        int[] best = new int[full];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int r = 0; r < m; r++) {
            int[] nxt = new int[full];
            Arrays.fill(nxt, -1);
            for (int i = 0; i < count; i++) {
                int cur = patterns[i];
                if ((cur & ~good[r]) != 0) continue;
                int ones = Integer.bitCount(cur);
                int blocked = (cur << 1) | (cur >> 1);
                for (int j = 0; j < count; j++) {
                    int prev = patterns[j];
                    if (best[prev] < 0 || (prev & blocked) != 0) continue;
                    nxt[cur] = Math.max(nxt[cur], best[prev] + ones);
                }
            }
            best = nxt;
        }
        int answer = 0;
        for (int value : best) answer = Math.max(answer, value);
        return answer;
    }
}
