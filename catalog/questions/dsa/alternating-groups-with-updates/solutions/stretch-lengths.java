import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] numberOfAlternatingGroups(int[] colors, int[][] queries) {
        int n = colors.length;
        int[] col = colors.clone();
        // cut[p] is 1 when tile p and the tile after it have the same colour.
        int[] cut = new int[n];
        int m = 0;  // number of cuts
        for (int p = 0; p < n; p++) {
            cut[p] = col[p] == col[(p + 1) % n] ? 1 : 0;
            m += cut[p];
        }
        int[] kept = new int[n + 1];  // kept[length] is how many stretches have that many tiles
        for (int p = 0; p < n; p++) {
            if (cut[p] == 0) continue;
            int length = 1;  // walk back from this cut to the one before; a single cut finds itself after n tiles
            while (cut[(p - length + n) % n] == 0) length++;
            kept[length]++;
        }

        List<Integer> answers = new ArrayList<>();
        for (int[] q : queries) {
            if (q[0] == 1) {
                int size = q[1];
                if (m == 0) {
                    answers.add(n);  // no cuts: every starting tile begins an alternating group
                } else {
                    int stretchesLong = 0, tilesLong = 0;
                    for (int length = size; length <= n; length++) {
                        stretchesLong += kept[length];
                        tilesLong += length * kept[length];
                    }
                    int tail = size - 1;  // the last tiles of a stretch, too close to its end to start a group
                    int count = tilesLong - tail * stretchesLong;
                    answers.add(count);
                }
            } else {
                int idx = q[1], color = q[2];
                col[idx] = color;
                int[] touched = {(idx - 1 + n) % n, idx};
                for (int p : touched) {
                    int now = col[p] == col[(p + 1) % n] ? 1 : 0;
                    if (now == cut[p]) continue;
                    int others = m - cut[p];
                    cut[p] = now;
                    int sign = now == 1 ? 1 : -1;
                    m += sign;
                    if (others == 0) {  // the only cut comes or goes: one stretch covers the ring
                        kept[n] += sign;
                        continue;
                    }
                    int a = (p - 1 + n) % n;  // the nearest cut behind
                    while (cut[a] == 0) a = (a - 1 + n) % n;
                    int b = (p + 1) % n;  // the nearest cut ahead
                    while (cut[b] == 0) b = (b + 1) % n;
                    int left = (p - a + n) % n, right = (b - p + n) % n;
                    int whole = left + right;
                    kept[whole] -= sign;
                    kept[left] += sign;
                    kept[right] += sign;
                }
            }
        }

        int[] result = new int[answers.size()];
        for (int i = 0; i < result.length; i++) result[i] = answers.get(i);
        return result;
    }
}
