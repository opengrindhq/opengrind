class Solution {
    public int countTestedDevices(int[] batteryPercentages) {
        int testsRun = 0;
        for (int device = 0; device < batteryPercentages.length; device++) {
            // Each earlier test took one percent, until the battery was empty.
            int remaining = batteryPercentages[device] - testsRun;
            if (remaining > 0) {
                testsRun++;
            }
        }
        return testsRun;
    }
}
