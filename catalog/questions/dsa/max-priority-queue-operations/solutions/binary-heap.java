class Solution {
    public int[] maxPriorityQueuePops(int[] kinds, int[] values) {
        int[] heap = new int[kinds.length];
        int size = 0;
        int[] out = new int[kinds.length];
        int count = 0;
        for (int op = 0; op < kinds.length; op++) {
            if (kinds[op] == 1) {
                int i = size++;
                heap[i] = values[op];
                while (i > 0) {
                    int parent = (i - 1) / 2;
                    if (heap[parent] >= heap[i]) break;
                    int t = heap[parent];
                    heap[parent] = heap[i];
                    heap[i] = t;
                    i = parent;
                }
            } else if (size == 0) {
                out[count++] = -1;
            } else {
                out[count++] = heap[0];
                int last = heap[--size];
                heap[0] = last;
                int i = 0;
                while (true) {
                    int left = 2 * i + 1, right = left + 1, big = i;
                    if (left < size && heap[left] > heap[big]) big = left;
                    if (right < size && heap[right] > heap[big]) big = right;
                    if (big == i) break;
                    int t = heap[big];
                    heap[big] = heap[i];
                    heap[i] = t;
                    i = big;
                }
            }
        }
        return Arrays.copyOf(out, count);
    }
}
