class Solution {
    public int maximumRobots(int[] chargeTimes, int[] runningCosts, long budget) {
        int n = chargeTimes.length;
        // Charge times still in the window, largest first; the front is the window's largest charge.
        Deque<Integer> charges = new ArrayDeque<>();
        int left = 0;
        long runningSum = 0;
        int best = 0;
        for (int right = 0; right < n; right++) {
            while (!charges.isEmpty() && charges.peekLast() < chargeTimes[right]) {
                charges.pollLast();
            }
            charges.addLast(chargeTimes[right]);
            runningSum += runningCosts[right];
            while (!charges.isEmpty() && charges.peekFirst() + (long) (right - left + 1) * runningSum > budget) {
                if (chargeTimes[left] == charges.peekFirst()) {
                    charges.pollFirst();
                }
                runningSum -= runningCosts[left];
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
