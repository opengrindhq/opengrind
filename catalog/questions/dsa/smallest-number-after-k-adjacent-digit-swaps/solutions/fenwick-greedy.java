class Solution {
    public String minInteger(String num, int k) {
        int n = num.length();
        // Fenwick tree over the original positions: 1 while the digit there is still unplaced.
        int[] tree = new int[n + 1];
        // Original positions of each digit, earliest first. head[d] is the next one to place.
        int[][] where = new int[10][n];
        int[] count = new int[10];
        int[] head = new int[10];
        for (int i = 0; i < n; i++) {
            update(tree, i, 1);
            int digit = num.charAt(i) - '0';
            where[digit][count[digit]++] = i;
        }
        StringBuilder out = new StringBuilder();
        for (int step = 0; step < n; step++) {
            for (int d = 0; d < 10; d++) {
                if (head[d] < count[d]) {
                    int p = where[d][head[d]];
                    int cost = unplacedBefore(tree, p);
                    boolean affordable = cost <= k;
                    if (affordable) {
                        k -= cost;
                        head[d]++;
                        update(tree, p, -1);
                        out.append((char) ('0' + d));
                        break;
                    }
                }
            }
        }
        return out.toString();
    }

    private static void update(int[] tree, int i, int delta) {
        for (int j = i + 1; j < tree.length; j += j & -j) {
            tree[j] += delta;
        }
    }

    private static int unplacedBefore(int[] tree, int p) {
        int total = 0;
        for (int j = p; j > 0; j -= j & -j) {
            total += tree[j];
        }
        return total;
    }
}
