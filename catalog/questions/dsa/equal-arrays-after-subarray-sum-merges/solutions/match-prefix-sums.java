class Solution {
    public int maxEqualLength(int[] a, int[] b) {
        long sumA = 0, sumB = 0;
        for (int x : a) sumA += x;
        for (int y : b) sumB += y;
        if (sumA != sumB) return -1;
        Set<Long> seen = new HashSet<>();
        long totalA = 0, totalB = 0;
        int count = 0;
        for (int x : a) {
            totalA += x;
            seen.add(totalA);
        }
        for (int y : b) {
            totalB += y;
            if (seen.contains(totalB)) count++;
        }
        return count;
    }
}
