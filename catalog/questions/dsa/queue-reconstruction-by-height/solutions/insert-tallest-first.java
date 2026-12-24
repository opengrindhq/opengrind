class Solution {
    public int[][] reconstructQueue(int[][] people) {
        // Tallest first. Among equals, the smaller count first.
        int[][] order = people.clone();
        Arrays.sort(order, (x, y) -> x[0] != y[0] ? Integer.compare(y[0], x[0]) : Integer.compare(x[1], y[1]));
        List<int[]> queue = new ArrayList<>();
        for (int[] person : order) {
            int height = person[0], ahead = person[1];
            // Everyone already placed is at least as tall, so the count is exactly the index.
            queue.add(ahead, new int[] {height, ahead});
        }
        return queue.toArray(new int[0][]);
    }
}
