class Solution {
    public int[][] shortestSupersequenceCounts(String[] words) {
        boolean[] present = new boolean[26];
        for (String w : words) {
            for (char c : w.toCharArray()) present[c - 'a'] = true;
        }
        int[] index = new int[26];
        Arrays.fill(index, -1);
        int[] letters = new int[26];
        int m = 0;
        for (int c = 0; c < 26; c++) {
            if (present[c]) {
                index[c] = m;
                letters[m++] = c;
            }
        }
        int[] into = new int[m];
        int forced = 0;
        for (String w : words) {
            int a = index[w.charAt(0) - 'a'], b = index[w.charAt(1) - 'a'];
            if (a == b) {
                forced |= 1 << a;
            } else {
                into[b] |= 1 << a;
            }
        }
        boolean[] good = new boolean[1 << m];
        good[0] = true;
        for (int mask = 1; mask < (1 << m); mask++) {
            if ((mask & forced) != 0) continue;
            int first = -1, rest = mask;
            for (int v = 0; v < m; v++) {
                if (((mask >> v) & 1) != 0 && (into[v] & mask) == 0) {
                    first = v;
                    rest = mask ^ (1 << v);
                    break;
                }
            }
            boolean fits = first != -1 && good[rest];
            good[mask] = fits;
        }
        int most = 0;
        for (int mask = 0; mask < (1 << m); mask++) {
            if (good[mask]) most = Math.max(most, Integer.bitCount(mask));
        }
        List<int[]> out = new ArrayList<>();
        for (int mask = 0; mask < (1 << m); mask++) {
            if (good[mask] && Integer.bitCount(mask) == most) {
                int[] vec = new int[26];
                for (int i = 0; i < m; i++) vec[letters[i]] = ((mask >> i) & 1) != 0 ? 1 : 2;
                out.add(vec);
            }
        }
        return out.toArray(new int[0][]);
    }
}
