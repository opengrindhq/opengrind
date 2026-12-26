class Solution {
    public int[] findPermutation(String s) {
        int n = s.length() + 1;
        int[] result = new int[n];
        int[] held = new int[n];
        int top = 0;
        int out = 0;
        for (int i = 0; i < n; i++) {
            int number = i + 1;
            held[top++] = number;
            // A rise, or the end of the pattern, empties the pile: the newest number comes off first.
            if (i == n - 1 || s.charAt(i) == 'I') {
                while (top > 0) {
                    result[out++] = held[--top];
                }
            }
        }
        return result;
    }
}
