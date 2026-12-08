class Solution {
    public int countIdealNumbersInRange(int low, int high) {
        int count = 0;
        for (long p3 = 1; p3 <= high; p3 *= 3) {
            for (long v = p3; v <= high; v *= 5) {
                if (v >= low) count++;
            }
        }
        return count;
    }
}
