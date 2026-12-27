class Solution {
    public int kthSmallest(int[][] arrays, int k) {
        // The front of an array is its first value not taken yet: {value, array, position}.
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        for (int i = 0; i < arrays.length; i++) {
            heap.offer(new int[]{arrays[i][0], i, 0});
        }
        int value = 0;
        for (int step = 0; step < k; step++) {
            int[] top = heap.poll();
            value = top[0];
            int i = top[1], j = top[2];
            if (j + 1 < arrays[i].length) {
                int following = arrays[i][j + 1];
                heap.offer(new int[]{following, i, j + 1});
            }
        }
        return value;
    }
}
