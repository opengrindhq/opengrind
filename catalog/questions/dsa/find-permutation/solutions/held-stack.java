class Solution {
    public int[] findPermutation(String s) {
        int n = s.length() + 1;
        int[] result = new int[n];
        int[] held = new int[n];
        int top = 0;
        int out = 0;
        for (int i = 0; i < n; i++) {
            held[top++] = i + 1;
            // A rise, or the end of the pattern, releases everything held so far, last one first.
            if (i == n - 1 || s.charAt(i) == 'I') {
                while (top > 0) {
                    result[out++] = held[--top];
                }
            }
        }
        return result;
    }
}
