class Solution {
    public int maxTotalFruits(int[][] fruits, int startPos, int k) {
        int best = 0, total = 0, left = 0;
        for (int right = 0; right < fruits.length; right++) {
            int rightPos = fruits[right][0];
            total += fruits[right][1];
            while (left <= right) {
                int leftPos = fruits[left][0];
                // The cheapest walk goes to the nearer end of the run first, then across to the other end.
                int near = leftPos, far = rightPos;
                if (Math.abs(startPos - rightPos) < Math.abs(startPos - leftPos)) {
                    near = rightPos;
                    far = leftPos;
                }
                int trip = Math.abs(startPos - near);
                int gap = Math.abs(far - near);
                int cost = trip + gap;
                if (cost <= k) break;
                // Too many steps: no longer run from this spot can fit either.
                total -= fruits[left][1];
                left++;
            }
            best = Math.max(best, total);
        }
        return best;
    }
}
