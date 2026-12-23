class Solution {
    public boolean canCross(int[] stones) {
        int lastIndex = stones.length - 1;
        // Positions go up to 2^31 - 1, so a jump from one stone can pass the int range.
        Map<Long, Integer> index = new HashMap<>();
        for (int i = 0; i <= lastIndex; i++) index.put((long) stones[i], i);
        // Each state is {index of the stone the frog is on, length of its last jump}.
        // The first stone counts as a jump of 0, so the only first jump allowed is 1.
        Deque<int[]> stack = new ArrayDeque<>();
        stack.push(new int[] {0, 0});
        while (!stack.isEmpty()) {
            int[] state = stack.pop();
            int i = state[0], last = state[1];
            if (i == lastIndex) return true;
            long position = stones[i];
            int shorter = last - 1, longer = last + 1;
            for (int step = shorter; step <= longer; step++) {
                long landing = position + step;
                if (step <= 0) continue;
                Integer j = index.get(landing);
                if (j != null) stack.push(new int[] {j, step});
            }
        }
        return false;
    }
}
