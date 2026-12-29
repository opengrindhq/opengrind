class Solution {
    public int maxEqualShare(int[] boxes, int k) {
        long best = -1;  // the largest total that divides evenly
        int n = boxes.length;
        for (int start = 0; start < n; start++) {
            long total = 0;
            for (int end = start; end < n; end++) {
                total += boxes[end];
                int leftover = (int) (total % k);
                if (leftover == 0 && total > best) {
                    best = total;
                }
            }
        }
        return best >= 0 ? (int) (best / k) : -1;
    }
}
