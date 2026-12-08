class Solution {
    public long interchangeableRectangles(int[][] rectangles) {
        HashMap<Long, Long> seen = new HashMap<>();
        long total = 0;
        for (int[] r : rectangles) {
            int width = r[0], height = r[1];
            int g = gcd(width, height);
            long key = (long) (width / g) * 200001L + (height / g);
            long before = seen.getOrDefault(key, 0L);
            total += before;
            seen.put(key, before + 1);
        }
        return total;
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
