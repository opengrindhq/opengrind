class Solution {
    public int largestStrongPairXor(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        final int BITS = 20;
        // A binary trie of the window's values. Node 0 is the root and a link of 0 means no child.
        int capacity = values.length * BITS + 2;
        int[] zero = new int[capacity], one = new int[capacity], count = new int[capacity];
        int nodes = 1;

        int best = 0, left = 0;
        for (int right = 0; right < values.length; right++) {
            int y = values[right];
            nodes = change(zero, one, count, nodes, BITS, y, 1);
            // A value x can pair with y only when 2 * x >= y.
            while (2L * values[left] < y) {
                nodes = change(zero, one, count, nodes, BITS, values[left], -1);
                left++;
            }
            best = Math.max(best, largestXorWith(zero, one, count, BITS, y));
        }
        return best;
    }

    private int change(int[] zero, int[] one, int[] count, int nodes, int bits, int value, int delta) {
        int node = 0;
        for (int b = bits - 1; b >= 0; b--) {
            int[] links = ((value >> b) & 1) == 1 ? one : zero;
            if (links[node] == 0) {
                links[node] = nodes++;
            }
            node = links[node];
            count[node] += delta;
        }
        return nodes;
    }

    private int largestXorWith(int[] zero, int[] one, int[] count, int bits, int value) {
        int node = 0, result = 0;
        for (int b = bits - 1; b >= 0; b--) {
            int bit = (value >> b) & 1;
            int[] want = bit == 1 ? zero : one;
            int[] other = bit == 1 ? one : zero;
            int nxt = want[node];
            if (nxt != 0 && count[nxt] > 0) {
                result |= 1 << b;
                node = nxt;
            } else {
                node = other[node];
            }
        }
        return result;
    }
}
