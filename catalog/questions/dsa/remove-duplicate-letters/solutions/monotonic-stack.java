class Solution {
    public String removeDuplicateLetters(String s) {
        int[] last = new int[26]; // where each letter appears for the last time
        for (int i = 0; i < s.length(); i++) {
            last[s.charAt(i) - 'a'] = i;
        }
        StringBuilder stack = new StringBuilder(); // the answer so far
        boolean[] onStack = new boolean[26];
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (onStack[ch - 'a']) {
                continue;
            }
            // A bigger letter makes room only if a copy of it is still ahead.
            while (stack.length() > 0 && stack.charAt(stack.length() - 1) > ch
                    && last[stack.charAt(stack.length() - 1) - 'a'] > i) {
                char popped = stack.charAt(stack.length() - 1);
                stack.setLength(stack.length() - 1);
                onStack[popped - 'a'] = false;
            }
            stack.append(ch);
            onStack[ch - 'a'] = true;
        }
        return stack.toString();
    }
}
