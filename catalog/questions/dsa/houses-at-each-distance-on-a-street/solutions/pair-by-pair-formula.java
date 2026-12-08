class Solution {
    public int[] countPairsByDistance(int n, int x, int y) {
        int[] counts = new int[n];
        for (int a = 1; a <= n; a++) {
            for (int b = a + 1; b <= n; b++) {
                int walk = b - a;
                int cross = Math.min(Math.abs(a - x) + 1 + Math.abs(b - y), Math.abs(a - y) + 1 + Math.abs(b - x));
                counts[Math.min(walk, cross) - 1] += 2;
            }
        }
        return counts;
    }
}
