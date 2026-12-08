class Solution {
    public int numberOfPoints(int[][] nums) {
        int[] change = new int[102];
        for (int[] car : nums) {
            change[car[0]]++;
            change[car[1] + 1]--;
        }
        int covered = 0, carsOverPoint = 0;
        for (int x = 1; x <= 100; x++) {
            carsOverPoint += change[x];
            if (carsOverPoint > 0) covered++;
        }
        return covered;
    }
}
