class Solution {
    public int kthSmallest(int[][] arrays, int k) {
        // Each entry is {value, array index, position in that array}.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        for (int i = 0; i < arrays.length; i++) {
            heap.offer(new int[]{arrays[i][0], i, 0});
        }
        int value = 0;
        for (int step = 0; step < k; step++) {
            int[] top = heap.poll();
            value = top[0];
            int arrayIndex = top[1], pos = top[2];
            if (pos + 1 < arrays[arrayIndex].length) {
                heap.offer(new int[]{arrays[arrayIndex][pos + 1], arrayIndex, pos + 1});
            }
        }
        return value;
    }
}
