class Solution {
    public void reverseStack(int[] stack) {
        reverse(stack, stack.length);
    }

    // The stack is stack[0..size-1], with the top at index size - 1.
    private void reverse(int[] stack, int size) {
        if (size <= 1) return;
        int top = stack[size - 1];
        reverse(stack, size - 1);
        insertAtBottom(stack, size - 1, top);
    }

    // Puts value under the size values held in stack[0..size-1].
    private void insertAtBottom(int[] stack, int size, int value) {
        if (size == 0) {
            stack[0] = value;
            return;
        }
        int above = stack[size - 1];
        insertAtBottom(stack, size - 1, value);
        stack[size] = above;
    }
}
