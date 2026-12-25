class Solution {
    public boolean canThreePartsEqualSum(int[] arr) {
        long total = 0;
        for (int x : arr) total += x;
        if (total % 3 != 0) return false;
        long target = total / 3;
        long running = 0;
        int cuts = 0;
        // The last element is never a cut: the third part must be non-empty.
        for (int i = 0; i + 1 < arr.length; i++) {
            long partSum = running + arr[i];
            if (partSum == target) {
                cuts++;
                running = 0; // the next part starts empty
            } else {
                running = partSum;
            }
        }
        return cuts >= 2;
    }
}
