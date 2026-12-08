class Solution {
    public int[] sortNearlySorted(int[] arr, int k) {
        PriorityQueue<Integer> heap = new PriorityQueue<>();
        for (int i = 0; i <= k; i++) {
            heap.add(arr[i]);
        }
        int[] out = new int[arr.length];
        int o = 0;
        for (int i = k + 1; i < arr.length; i++) {
            out[o++] = heap.poll();
            heap.add(arr[i]);
        }
        while (!heap.isEmpty()) {
            out[o++] = heap.poll();
        }
        return out;
    }
}
