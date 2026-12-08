class Solution {
    public boolean verifyPreorder(int[] preorder) {
        int floor = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        for (int value : preorder) {
            if (value < floor) return false;
            while (!stack.isEmpty() && stack.peek() < value) {
                floor = stack.pop();
            }
            stack.push(value);
        }
        return true;
    }
}
