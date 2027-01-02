class Solution {
    public int minimumOperations(int[] nums, int start, int goal) {
        Map<Integer, Integer> steps = new HashMap<>();
        steps.put(start, 0);
        int[] queue = new int[1001];
        int head = 0, tail = 0;
        queue[tail++] = start;
        while (head < tail) {
            int x = queue[head++];
            int stepsHere = steps.get(x);
            int nextSteps = stepsHere + 1;
            for (int num : nums) {
                int[] moves = {x + num, x - num, x ^ num};
                for (int y : moves) {
                    // The goal is checked before the range: the last step may land outside 0 to 1000.
                    if (y == goal) return nextSteps;
                    if (y >= 0 && y <= 1000 && !steps.containsKey(y)) {
                        steps.put(y, nextSteps);
                        queue[tail++] = y;
                    }
                }
            }
        }
        return -1;
    }
}
