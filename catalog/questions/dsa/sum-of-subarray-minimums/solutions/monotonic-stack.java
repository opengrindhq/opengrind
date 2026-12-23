class Solution {
    public int sumSubarrayMins(int[] arr) {
        final long MOD = 1_000_000_007L;
        int n = arr.length;
        // left[i]: how many starts arr[i] can pair with, back to the nearest strictly smaller value.
        // right[i]: how many ends it can pair with, on to the nearest smaller-or-equal value.
        // The tie rule gives each piece exactly one owner: its rightmost smallest value.
        int[] left = new int[n];
        int[] right = new int[n];
        Deque<Integer> stack = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            while (!stack.isEmpty() && arr[stack.peek()] >= arr[i]) {
                stack.pop();
            }
            int before = stack.isEmpty() ? -1 : stack.peek();
            stack.push(i);
            int starts = i - before;
            left[i] = starts;
        }
        stack.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!stack.isEmpty() && arr[stack.peek()] > arr[i]) {
                stack.pop();
            }
            int after = stack.isEmpty() ? n : stack.peek();
            stack.push(i);
            int ends = after - i;
            right[i] = ends;
        }
        long total = 0;
        for (int k = 0; k < n; k++) {
            long pieces = (long) left[k] * right[k]; // any of its starts with any of its ends
            long added = arr[k] * pieces;
            total = (total + added) % MOD;
        }
        return (int) total;
    }
}
