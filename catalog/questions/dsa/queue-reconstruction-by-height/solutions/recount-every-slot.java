class Solution {
    public int[][] reconstructQueue(int[][] people) {
        // Tallest first. Among equals, the smaller count first.
        int[][] order = people.clone();
        Arrays.sort(order, (x, y) -> x[0] != y[0] ? Integer.compare(y[0], x[0]) : Integer.compare(x[1], y[1]));
        List<int[]> queue = new ArrayList<>();
        for (int[] person : order) {
            int height = person[0], ahead = person[1];
            // Try each slot from the front, and count from scratch the people it would put in front.
            for (int slot = 0; slot <= queue.size(); slot++) {
                int count = 0;
                for (int i = 0; i < slot; i++) {
                    if (queue.get(i)[0] >= height) count++;
                }
                if (count == ahead) {
                    queue.add(slot, new int[] {height, ahead});
                    break;
                }
            }
        }
        return queue.toArray(new int[0][]);
    }
}
