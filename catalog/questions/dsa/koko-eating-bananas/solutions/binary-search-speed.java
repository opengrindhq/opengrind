class Solution {
    public int minEatingSpeed(int[] piles, int h) {
        long low = 1, high = 1;
        for (int pile : piles) {
            high = Math.max(high, pile);
        }
        while (low < high) {
            long mid = (low + high) / 2;
            long hours = 0;
            for (int pile : piles) {
                hours += (pile + mid - 1) / mid;
            }
            if (hours <= h) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return (int) low;
    }
}
