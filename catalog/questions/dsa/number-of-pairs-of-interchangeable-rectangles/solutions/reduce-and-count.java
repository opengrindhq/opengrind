class Solution {
    public long interchangeableRectangles(int[][] rectangles) {
        HashMap<Long, Long> seen = new HashMap<>();
        long total = 0;
        for (int[] r : rectangles) {
            int width = r[0], height = r[1];
            int a = width, b = height;
            while (b != 0) {
                int t = a % b;
                a = b;
                b = t;
            }
            int side = a;  // the largest whole number that divides both
            int across = width / side;
            int down = height / side;
            // Both numbers packed into one; down is always below 200001.
            long key = across * 200001L + down;
            long before = seen.getOrDefault(key, 0L);
            total += before;
            seen.put(key, before + 1);
        }
        return total;
    }
}
