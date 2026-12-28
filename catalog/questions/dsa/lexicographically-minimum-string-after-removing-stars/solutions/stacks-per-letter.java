class Solution {
    public String clearStars(String s) {
        int n = s.length();
        int[][] stacks = new int[26][n];
        int[] tops = new int[26];
        boolean[] removed = new boolean[n];
        for (int i = 0; i < n; i++) {
            char ch = s.charAt(i);
            if (ch == '*') {
                removed[i] = true;
                for (int c = 0; c < 26; c++) {
                    if (tops[c] > 0) { // the first letter still waiting is the smallest
                        int closest = stacks[c][--tops[c]];
                        removed[closest] = true;
                        break;
                    }
                }
            } else {
                int c = ch - 'a';
                stacks[c][tops[c]++] = i;
            }
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < n; i++) {
            if (!removed[i]) out.append(s.charAt(i));
        }
        return out.toString();
    }
}
