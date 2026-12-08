class Solution {
    public List<List<Integer>> kClosest(int[][] points, int k) {
        // Max-heap of {squared distance, index}: the farthest kept point is on top.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(b[0], a[0]));
        for (int i = 0; i < points.length; i++) {
            int d = points[i][0] * points[i][0] + points[i][1] * points[i][1];
            heap.add(new int[] {d, i});
            if (heap.size() > k) {
                heap.poll();
            }
        }
        List<List<Integer>> answer = new ArrayList<>();
        for (int[] entry : heap) {
            answer.add(Arrays.asList(points[entry[1]][0], points[entry[1]][1]));
        }
        return answer;
    }
}
