class Solution {
    public boolean verifyPreorder(int[] preorder) {
        int floor = 0;  // every later number must be bigger than this
        Deque<Integer> stack = new ArrayDeque<>();  // numbers whose left side can still grow, smallest on top
        for (int value : preorder) {
            if (value < floor) return false;
            while (!stack.isEmpty() && stack.peek() < value) {
                floor = stack.pop();  // its left side is over
            }
            stack.push(value);
        }
        return true;
    }
}
