class Solution {
    public String postfixToPrefix(String expr) {
        int n = expr.length();
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(left, -1);
        Arrays.fill(right, -1);
        int[] pending = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            char ch = expr.charAt(i);
            if (Character.isLetter(ch)) {
                pending[top++] = i;
            } else {
                right[i] = pending[--top];
                left[i] = pending[--top];
                pending[top++] = i;
            }
        }
        StringBuilder out = new StringBuilder();
        int[] todo = new int[n];
        int t = 0;
        todo[t++] = pending[top - 1];
        while (t > 0) {
            int v = todo[--t];
            out.append(expr.charAt(v));
            if (right[v] != -1) todo[t++] = right[v];
            if (left[v] != -1) todo[t++] = left[v];
        }
        return out.toString();
    }
}
