class Solution {
    public int[] reverseFirstK(int[] queue, int k) {
        Deque<Integer> stack = new ArrayDeque<>();
        for (int i = 0; i < k; i++) {
            stack.push(queue[i]);
        }
        int[] out = new int[queue.length];
        int p = 0;
        while (!stack.isEmpty()) {
            out[p++] = stack.pop();
        }
        for (int i = k; i < queue.length; i++) {
            out[p++] = queue[i];
        }
        return out;
    }
}
