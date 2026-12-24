class Solution {
    public int leastBricks(int[][] wall) {
        // Positions can pass 2^31, so they are held in a long.
        long width = 0;
        for (int brick : wall[0]) width += brick;
        int fewest = wall.length;
        for (long line = 1; line < width; line++) {
            List<Integer> cut = new ArrayList<>(); // the rows whose brick this line crosses
            for (int i = 0; i < wall.length; i++) {
                long position = 0;
                for (int brick : wall[i]) {
                    position += brick;
                    if (position >= line) break;
                }
                // The brick reached ends past the line, so the line runs through it.
                if (position > line) cut.add(i);
            }
            fewest = Math.min(fewest, cut.size());
        }
        return fewest;
    }
}
