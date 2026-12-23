class Solution {
    public int[] sortNearlySorted(int[] arr, int k) {
        PriorityQueue<Integer> heap = new PriorityQueue<>();
        // Every value that could belong in slot 0.
        for (int i = 0; i <= k; i++) {
            heap.add(arr[i]);
        }
        int[] out = new int[arr.length];
        int slot = 0;
        for (int i = k + 1; i < arr.length; i++) {
            // arr[i] and everything after it is more than k places from the slot being filled.
            int smallest = heap.poll();
            out[slot++] = smallest;
            heap.add(arr[i]);  // now the next slot's candidates are all in
        }
        while (!heap.isEmpty()) {
            int smallest = heap.poll();
            out[slot++] = smallest;
        }
        return out;
    }
}
