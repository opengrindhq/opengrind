class Solution {
    public int countTestedDevices(int[] batteryPercentages) {
        int[] left = batteryPercentages.clone();
        int tested = 0;
        for (int device = 0; device < left.length; device++) {
            if (left[device] > 0) {
                tested++;
                // The test drains every later device, and none goes below zero.
                for (int later = device + 1; later < left.length; later++) {
                    left[later] = Math.max(0, left[later] - 1);
                }
            }
        }
        return tested;
    }
}
