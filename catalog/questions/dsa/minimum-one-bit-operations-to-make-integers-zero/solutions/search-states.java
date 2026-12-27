class Solution {
    public int minimumOneBitOperations(int n) {
        Map<Integer, Integer> steps = new HashMap<>();
        steps.put(n, 0);
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(n);
        while (!queue.isEmpty()) {
            int value = queue.poll();
            int moves = steps.get(value);
            if (value == 0) return moves;
            int lowest = value & -value;
            int first = value ^ 1;              // flip bit 0
            int second = value ^ (lowest << 1); // flip the bit just above the lowest 1
            for (int nxt : new int[] {first, second}) {
                if (!steps.containsKey(nxt)) {
                    steps.put(nxt, moves + 1);
                    queue.add(nxt);
                }
            }
        }
        return -1;
    }
}
