class Solution {
    public int countPops(int[] strengths) {
        Deque<Integer> stack = new ArrayDeque<>();
        int total = 0;
        for (int value : strengths) {
            while (!stack.isEmpty() && stack.peek() <= value) {
                stack.pop();
                total++;
            }
            stack.push(value);
        }
        return total;
    }
}
