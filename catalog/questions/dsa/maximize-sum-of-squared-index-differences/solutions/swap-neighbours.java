class Solution {
    public long maxSquaredIndexSum(int[] x) {
        int[] order = x.clone();
        long total = 0;
        for (int i = 0; i < order.length; i++) {
            long gap = order[i] - i;
            total += gap * gap;
        }
        int right = 1;
        while (right < order.length) {
            int left = right - 1;
            int first = order[left];
            int second = order[right];
            int diff = second - first;
            if (diff > 0) {  // the larger value sits later: swap the two
                order[left] = second;
                order[right] = first;
                total += 2 * diff;
                right = Math.max(left, 1);  // the pair before may now be wrong
            } else {
                right++;
            }
        }
        return total;
    }
}
