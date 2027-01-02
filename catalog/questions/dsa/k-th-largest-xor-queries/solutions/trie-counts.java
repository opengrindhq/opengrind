class Solution {
    public int[] kthLargestXorQueries(int[] kinds, int[] xs, int[] ks) {
        // Each value is a path of its 30 bits from node 1, highest first.
        // counts[node] is how many stored values pass through it.
        HashMap<Long, Integer> counts = new HashMap<>();
        int[] outputs = new int[kinds.length];
        int m = 0;
        for (int i = 0; i < kinds.length; i++) {
            if (kinds[i] == 1) {
                add(counts, xs[i]);
            } else {
                long v = kth(counts, ks[i]);
                long result = (xs[i] ^ v) % 1000000007L;
                outputs[m++] = (int) result;
                add(counts, result);
            }
        }
        return Arrays.copyOf(outputs, m);
    }

    private static void add(HashMap<Long, Integer> counts, long value) {
        long node = 1;
        counts.merge(node, 1, Integer::sum);
        for (int bit = 29; bit >= 0; bit--) {
            node = node * 2 + ((value >> bit) & 1);
            counts.merge(node, 1, Integer::sum);
        }
    }

    private static long kth(HashMap<Long, Integer> counts, int k) {
        long node = 1, value = 0;
        for (int level = 0; level < 30; level++) {
            // The 1 branch: its values are all larger than those in the 0 branch.
            long right = node * 2 + 1;
            int rightCount = counts.getOrDefault(right, 0);
            if (rightCount >= k) {
                node = right;
                value = value * 2 + 1;
            } else {
                k -= rightCount;
                node = right - 1;
                value = value * 2;
            }
        }
        return value;
    }
}
