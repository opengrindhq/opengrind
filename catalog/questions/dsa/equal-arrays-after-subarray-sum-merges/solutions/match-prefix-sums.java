class Solution {
    public int maxEqualLength(int[] a, int[] b) {
        long sumA = 0, sumB = 0;
        for (int x : a) sumA += x;
        for (int y : b) sumB += y;
        if (sumA != sumB) return -1;
        Set<Long> seen = new HashSet<>();
        long total = 0;
        for (int x : a) {
            total += x;
            seen.add(total);
        }
        int count = 0;
        total = 0;
        for (int y : b) {
            total += y;
            if (seen.contains(total)) count++;
        }
        return count;
    }
}
