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
        List<int[]> out = new ArrayList<>();
        // size: how many letters appear once. Start with as many as possible, so few are doubled.
        for (int size = m; size >= 0 && out.isEmpty(); size--) {
            for (int once = 0; once < (1 << m); once++) {
                if ((once & forced) != 0 || Integer.bitCount(once) != size) continue;
                // Place the letters of once in order: each must have no arrow from one still left.
                int left = once;
                while (left != 0) {
                    int first = -1;
                    for (int v = 0; v < m; v++) {
                        if (((left >> v) & 1) != 0 && (into[v] & left) == 0) {
                            first = v;
                            break;
                        }
                    }
                    if (first == -1) break;
                    left ^= 1 << first;
                }
                if (left == 0) {
                    int[] vec = new int[26];
                    for (int i = 0; i < m; i++) vec[letters[i]] = ((once >> i) & 1) != 0 ? 1 : 2;
                    out.add(vec);
                }
            }
        }
        return out.toArray(new int[0][]);
    }
}
