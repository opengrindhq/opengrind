class Solution {
    public int minimumOperations(int[] nums, int start, int goal) {
        int[] steps = new int[1001];
        Arrays.fill(steps, -1);
        steps[start] = 0;
        int[] queue = new int[1001];
        int head = 0, tail = 0;
        queue[tail++] = start;
        while (head < tail) {
            int x = queue[head++];
            for (int num : nums) {
                int[] moves = {x + num, x - num, x ^ num};
                for (int y : moves) {
                    if (y == goal) return steps[x] + 1;
                    if (y >= 0 && y <= 1000 && steps[y] == -1) {
                        steps[y] = steps[x] + 1;
                        queue[tail++] = y;
                    }
                }
            }
        }
        return -1;
    }
}
