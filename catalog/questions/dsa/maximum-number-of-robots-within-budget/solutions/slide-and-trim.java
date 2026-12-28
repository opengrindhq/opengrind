class Solution {
    public int maximumRobots(int[] chargeTimes, int[] runningCosts, long budget) {
        int n = chargeTimes.length;
        // Charges that can still be the window's largest, largest first. Equal charges all stay.
        Deque<Integer> charges = new ArrayDeque<>();
        int left = 0;
        long runningSum = 0;
        int best = 0;
        for (int right = 0; right < n; right++) {
            int charge = chargeTimes[right];
            while (!charges.isEmpty() && charges.peekLast() < charge) {
                charges.pollLast(); // smaller than charge, and its robot leaves sooner
            }
            charges.addLast(charge);
            runningSum += runningCosts[right];
            int length = right - left + 1;
            int top = charges.peekFirst();
            long cost = top + length * runningSum;
            while (cost > budget) {
                if (chargeTimes[left] == top) {
                    charges.pollFirst(); // the largest charge leaves with its robot
                }
                runningSum -= runningCosts[left];
                left++;
                length--;
                top = charges.isEmpty() ? 0 : charges.peekFirst(); // an empty window costs nothing
                cost = top + length * runningSum;
            }
            best = Math.max(best, length);
        }
        return best;
    }
}
