class Solution {
    private static final long MOD = 1000000007L;

    public int findGoodStrings(int n, String s1, String s2, String evil) {
        int m = evil.length();
        int[] fail = new int[m];
        int matched = 0;
        for (int end = 1; end < m; end++) {
            while (matched > 0 && evil.charAt(end) != evil.charAt(matched)) {
                matched = fail[matched - 1];
            }
            if (evil.charAt(end) == evil.charAt(matched)) {
                matched++;
            }
            fail[end] = matched;
        }
        // step[st][c]: matched length after reading letter c from matched length st. m means evil appeared.
        int[][] step = new int[m][];
        for (int st = 0; st < m; st++) {
            int back = st > 0 ? fail[st - 1] : 0; // the shorter match left when the next letter doesn't continue
            int[] row = st > 0 ? step[back].clone() : new int[26];
            row[evil.charAt(st) - 'a'] = st + 1;
            step[st] = row;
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
            char letter = bound.charAt(i);
            long[] before = ways;
            long[] carried = new long[m]; // strings that were already below, one letter longer
            for (int st = 0; st < m; st++) {
                if (before[st] == 0) {
                    continue;
                }
                for (int[] mv : moves[st]) {
                    carried[mv[0]] = (carried[mv[0]] + before[st] * mv[1]) % MOD;
                }
            }
            long[] joined = new long[m]; // strings that go below the bound at this letter
            if (alive) {
                int limit = letter - 'a'; // how many letters are smaller
                for (int c = 0; c < limit; c++) {
                    int to = step[tight][c];
                    if (to < m) {
                        joined[to]++;
                    }
                }
                tight = step[tight][limit];
                alive = tight < m;
            }
            long[] after = new long[m];
            for (int st = 0; st < m; st++) {
                after[st] = (carried[st] + joined[st]) % MOD;
            }
            ways = after;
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
