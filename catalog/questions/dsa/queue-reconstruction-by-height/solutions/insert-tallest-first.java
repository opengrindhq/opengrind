class Solution {
    public int[][] reconstructQueue(int[][] people) {
        int[][] sorted = people.clone();
        Arrays.sort(sorted, (x, y) -> x[0] != y[0] ? Integer.compare(y[0], x[0]) : Integer.compare(x[1], y[1]));
        List<int[]> queue = new ArrayList<>();
        for (int[] p : sorted) {
            queue.add(p[1], p);
        }
        return queue.toArray(new int[0][]);
    }
}
