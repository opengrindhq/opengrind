class Solution {
    public String removeDuplicateLetters(String s) {
        int[] last = new int[26];
        for (int i = 0; i < s.length(); i++) {
            last[s.charAt(i) - 'a'] = i;
        }
        boolean[] onStack = new boolean[26];
        int[] stack = new int[26];
        int top = 0;
        for (int i = 0; i < s.length(); i++) {
            int c = s.charAt(i) - 'a';
            if (onStack[c]) {
                continue;
            }
            while (top > 0 && stack[top - 1] > c && last[stack[top - 1]] > i) {
                top--;
                onStack[stack[top]] = false;
            }
            stack[top++] = c;
            onStack[c] = true;
        }
        StringBuilder out = new StringBuilder();
        for (int k = 0; k < top; k++) {
            out.append((char) ('a' + stack[k]));
        }
        return out.toString();
    }
}
