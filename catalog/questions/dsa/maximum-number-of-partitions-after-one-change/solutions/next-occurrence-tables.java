import java.util.Arrays;

class Solution {
    public int maxPartitionsAfterOperations(String s, int k) {
        int n = s.length();
        int[][] nxt = new int[n + 1][26];
        Arrays.fill(nxt[n], n);
        for (int i = n - 1; i >= 0; i--) {
            nxt[i] = nxt[i + 1].clone();
            nxt[i][s.charAt(i) - 'a'] = i;
        }
        int[] fresh = new int[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            int[] vals = nxt[i].clone();
            Arrays.sort(vals);
            int cut = k < 26 ? vals[k] : n;
            fresh[i] = cut < n ? 1 + fresh[cut] : 1;
        }
        int best = fresh[0];
        int mask = 0, size = 0, cnt = 0;
        for (int p = 0; p < n; p++) {
            int[] row = nxt[p + 1];
            int[] vals = new int[26];
            int nv = 0;
            for (int c = 0; c < 26; c++) {
                if ((mask >> c & 1) == 0) vals[nv++] = row[c];
            }
            int[] open = Arrays.copyOf(vals, nv);
            Arrays.sort(open);
            int m = k - size;
            int a = m == 0 ? p : (m - 1 < nv ? open[m - 1] : n);
            int f = m < nv ? open[m] : n;
            for (int x = 0; x < 26; x++) {
                int e;
                if ((mask >> x & 1) == 1) e = f;
                else if (a < n && a < row[x]) e = a;
                else e = f;
                int total;
                if (e == p) {
                    int[] others = new int[25];
                    int no = 0;
                    for (int c = 0; c < 26; c++) {
                        if (c != x) others[no++] = row[c];
                    }
                    Arrays.sort(others);
                    int e2 = k - 1 < no ? others[k - 1] : n;
                    total = cnt + 2 + (e2 < n ? fresh[e2] : 0);
                } else if (e < n) {
                    total = cnt + 1 + fresh[e];
                } else {
                    total = cnt + 1;
                }
                best = Math.max(best, total);
            }
            int c = s.charAt(p) - 'a';
            if ((mask >> c & 1) == 1) {
                // letter already in the open piece
            } else if (size == k) {
                cnt++;
                mask = 1 << c;
                size = 1;
            } else {
                mask |= 1 << c;
                size++;
            }
        }
        return best;
    }
}
