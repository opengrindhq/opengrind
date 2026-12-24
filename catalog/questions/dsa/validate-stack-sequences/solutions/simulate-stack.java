class Solution {
    public boolean validateStackSequences(int[] pushed, int[] popped) {
        Deque<Integer> stack = new ArrayDeque<>();
        int nextPop = 0;
        for (int value : pushed) {
            stack.push(value);
            // Remove as soon as the top is the value the popped list wants next.
            while (!stack.isEmpty() && stack.peek() == popped[nextPop]) {
                stack.pop();
                nextPop++;
            }
        }
        return nextPop == popped.length;
    }
}
