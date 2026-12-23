class Solution {
    public int minEatingSpeed(int[] piles, int h) {
        long speed = 1;
        while (true) {
            // Each heap takes its bananas divided by the speed, rounded up: a short last hour is still an hour.
            long hours = 0;
            for (int pile : piles) {
                hours += (pile + speed - 1) / speed;
            }
            if (hours <= h) {
                return (int) speed;
            }
            speed++;
        }
    }
}
