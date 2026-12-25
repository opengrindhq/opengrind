class Solution {
    public String reverseParentheses(String s) {
        int n = s.length();
        int[] partner = new int[n];
        ArrayDeque<Integer> opened = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            char ch = s.charAt(i);
            if (ch == '(') {
                opened.push(i);
            } else if (ch == ')') {
                int j = opened.pop();
                partner[i] = j;
                partner[j] = i;
            }
        }
        StringBuilder out = new StringBuilder();
        int i = 0, step = 1;
        while (i < n) {
            char ch = s.charAt(i);
            if (ch == '(' || ch == ')') {
                int mate = partner[i];
                i = mate;
                step = -step;
            } else {
                out.append(ch);
            }
            i += step;
        }
        return out.toString();
    }
}
