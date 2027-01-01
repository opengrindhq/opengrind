import java.util.ArrayList;
import java.util.List;

class Solution {
    // Cuts (equal neighbours) and the stretches they leave, each kept in a binary indexed tree.
    private static class Ring {
        final int n;
        final int top;
        final int[] cutTree;
        final int[] stretchTree;
        final int[] tileTree;
        int m = 0;

        Ring(int n) {
            this.n = n;
            this.cutTree = new int[n + 1];
            this.stretchTree = new int[n + 1];
            this.tileTree = new int[n + 1];
            int t = 1;
            while (t * 2 <= n) t *= 2;
            this.top = t;
        }

        void cutAdd(int p, int d) {
            for (int i = p + 1; i <= n; i += i & -i) cutTree[i] += d;
        }

        int cutPrefix(int p) {
            int s = 0;
            for (int i = p; i > 0; i -= i & -i) s += cutTree[i];
            return s;
        }

        int cutKth(int k) {
            int pos = 0;
            for (int bit = top; bit > 0; bit >>= 1) {
                if (pos + bit <= n && cutTree[pos + bit] < k) {
                    pos += bit;
                    k -= cutTree[pos];
                }
            }
            return pos;
        }

        void arcAdd(int length, int sign) {
            int tiles = sign * length;
            for (int i = length; i <= n; i += i & -i) {
                stretchTree[i] += sign;
                tileTree[i] += tiles;
            }
        }

        int[] arcPrefix(int length) {
            int stretches = 0, tiles = 0;
            for (int i = length; i > 0; i -= i & -i) {
                stretches += stretchTree[i];
                tiles += tileTree[i];
            }
            return new int[] {stretches, tiles};
        }

        int dist(int a, int b) {
            int d = ((b - a) % n + n) % n;
            return d != 0 ? d : n;
        }

        void insertCut(int p) {
            if (m == 0) {
                arcAdd(n, 1);
            } else {
                int k = cutPrefix(p);
                int a = k > 0 ? cutKth(k) : cutKth(m);
                int k2 = cutPrefix(p + 1);
                int b = k2 < m ? cutKth(k2 + 1) : cutKth(1);
                arcAdd(dist(a, b), -1);
                arcAdd(dist(a, p), 1);
                arcAdd(dist(p, b), 1);
            }
            cutAdd(p, 1);
            m++;
        }

        void removeCut(int p) {
            cutAdd(p, -1);
            m--;
            if (m == 0) {
                arcAdd(n, -1);
                return;
            }
            int k = cutPrefix(p);
            int a = k > 0 ? cutKth(k) : cutKth(m);
            int k2 = cutPrefix(p + 1);
            int b = k2 < m ? cutKth(k2 + 1) : cutKth(1);
            arcAdd(dist(a, p), -1);
            arcAdd(dist(p, b), -1);
            arcAdd(dist(a, b), 1);
        }
    }

    public int[] numberOfAlternatingGroups(int[] colors, int[][] queries) {
        int n = colors.length;
        int[] col = colors.clone();
        Ring ring = new Ring(n);
        boolean[] cut = new boolean[n];
        for (int p = 0; p < n; p++) {
            cut[p] = col[p] == col[(p + 1) % n];
            if (cut[p]) ring.insertCut(p);
        }

        List<Integer> answers = new ArrayList<>();
        for (int[] q : queries) {
            if (q[0] == 1) {
                int size = q[1];
                if (ring.m == 0) {
                    answers.add(n);
                } else {
                    int tail = size - 1;
                    int[] shorter = ring.arcPrefix(tail);
                    int stretchesShort = shorter[0], tilesShort = shorter[1];
                    int stretchesLong = ring.m - stretchesShort;
                    int tilesLong = n - tilesShort;
                    int count = tilesLong - tail * stretchesLong;
                    answers.add(count);
                }
            } else {
                int idx = q[1], color = q[2];
                if (col[idx] != color) {
                    col[idx] = color;
                    int[] touched = {(idx - 1 + n) % n, idx};
                    for (int p : touched) {
                        boolean now = col[p] == col[(p + 1) % n];
                        if (now != cut[p]) {
                            cut[p] = now;
                            if (now) {
                                ring.insertCut(p);
                            } else {
                                ring.removeCut(p);
                            }
                        }
                    }
                }
            }
        }

        int[] result = new int[answers.size()];
        for (int i = 0; i < result.length; i++) result[i] = answers.get(i);
        return result;
    }
}
