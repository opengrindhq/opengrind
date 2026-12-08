class Solution {
    private static final long MOD = 1000000007L;

    public int findGoodStrings(int n, String s1, String s2, String evil) {
        int m = evil.length();
        int[] fail = new int[m];
        int matched = 0;
        for (int i = 1; i < m; i++) {
            while (matched > 0 && evil.charAt(i) != evil.charAt(matched)) {
                matched = fail[matched - 1];
            }
            if (evil.charAt(i) == evil.charAt(matched)) {
                matched++;
            }
            fail[i] = matched;
        }
        // step[st][c]: matched length after reading letter c from matched length st. m means evil appeared.
        int[][] step = new int[m][26];
        for (int st = 0; st < m; st++) {
            for (int c = 0; c < 26; c++) {
                if (evil.charAt(st) == 'a' + c) {
                    step[st][c] = st + 1;
                } else if (st > 0) {
                    step[st][c] = step[fail[st - 1]][c];
                }
            }
        }
        // moves[st]: pairs {next matched length, how many letters lead there}, leaving out letters that finish evil.
        int[][][] moves = new int[m][][];
        for (int st = 0; st < m; st++) {
            int[] cnt = new int[m + 1];
            for (int c = 0; c < 26; c++) {
                cnt[step[st][c]]++;
            }
            List<int[]> list = new ArrayList<>();
            for (int to = 0; to < m; to++) {
                if (cnt[to] > 0) {
                    list.add(new int[] {to, cnt[to]});
                }
            }
            moves[st] = list.toArray(new int[0][]);
        }
        long[] upper = countUpTo(n, s2, m, step, moves);
        long[] lower = countUpTo(n, s1, m, step, moves);
        long answer = (upper[0] - lower[0] + lower[1]) % MOD;
        if (answer < 0) {
            answer += MOD;
        }
        return (int) answer;
    }

    // Returns {good strings of length n at most bound, 1 if bound itself is good else 0}.
    private long[] countUpTo(int n, String bound, int m, int[][] step, int[][][] moves) {
        long[] ways = new long[m];
        int tight = 0;
        boolean alive = true;
        for (int i = 0; i < n; i++) {
            long[] nxt = new long[m];
            for (int st = 0; st < m; st++) {
                if (ways[st] == 0) {
                    continue;
                }
                for (int[] mv : moves[st]) {
                    nxt[mv[0]] = (nxt[mv[0]] + ways[st] * mv[1]) % MOD;
                }
            }
            if (alive) {
                int limit = bound.charAt(i) - 'a';
                for (int c = 0; c < limit; c++) {
                    int to = step[tight][c];
                    if (to < m) {
                        nxt[to] = (nxt[to] + 1) % MOD;
                    }
                }
                tight = step[tight][limit];
                alive = tight < m;
            }
            ways = nxt;
        }
        long total = 0;
        for (long w : ways) {
            total = (total + w) % MOD;
        }
        if (alive) {
            total = (total + 1) % MOD;
        }
        return new long[] {total, alive ? 1 : 0};
    }
}
