class Solution {
    public int maxEqualLength(int[] a, int[] b) {
        long sa = 0, sb = 0;
        for (int x : a) sa += x;
        for (int y : b) sb += y;
        if (sa != sb) return -1;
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
