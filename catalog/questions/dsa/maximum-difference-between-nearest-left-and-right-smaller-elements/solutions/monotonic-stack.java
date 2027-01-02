class Solution {
    private int[] smallerOnLeft(int[] arr) {
        int[] left = new int[arr.length];
        Deque<Integer> stack = new ArrayDeque<>(); // positions whose values rise from bottom to top
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            while (!stack.isEmpty() && arr[stack.peek()] >= value) stack.pop();
            if (!stack.isEmpty()) left[i] = arr[stack.peek()];
            stack.push(i);
        }
        return left;
    }

    private int[] smallerOnRight(int[] arr) {
        int[] right = new int[arr.length];
        Deque<Integer> stack = new ArrayDeque<>();
        for (int i = arr.length - 1; i >= 0; i--) {
            int value = arr[i];
            while (!stack.isEmpty() && arr[stack.peek()] >= value) stack.pop();
            if (!stack.isEmpty()) right[i] = arr[stack.peek()];
            stack.push(i);
        }
        return right;
    }

    public int maxNearestSmallerDiff(int[] arr) {
        int[] left = smallerOnLeft(arr);
        int[] right = smallerOnRight(arr);
        int best = 0;
        for (int i = 0; i < arr.length; i++) {
            int difference = Math.abs(left[i] - right[i]);
            best = Math.max(best, difference);
        }
        return best;
    }
}
