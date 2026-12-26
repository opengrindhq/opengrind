class Solution {
    public int[] maxPriorityQueuePops(int[] kinds, int[] values) {
        int[] pool = new int[kinds.length];
        int size = 0;
        int[] out = new int[kinds.length];
        int count = 0;
        for (int op = 0; op < kinds.length; op++) {
            if (kinds[op] == 1) {
                pool[size++] = values[op];
            } else if (size == 0) {
                out[count++] = -1;
            } else {
                int best = 0;
                for (int i = 1; i < size; i++) {
                    if (pool[i] > pool[best]) best = i;
                }
                out[count++] = pool[best];
                pool[best] = pool[--size];
            }
        }
        return Arrays.copyOf(out, count);
    }
}
