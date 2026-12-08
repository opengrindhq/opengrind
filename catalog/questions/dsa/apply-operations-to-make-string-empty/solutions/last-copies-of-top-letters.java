class Solution {
    public String lastNonEmptyString(String s) {
        int[] count = new int[26];
        int[] last = new int[26];
        for (int i = 0; i < s.length(); i++) {
            int c = s.charAt(i) - 'a';
            count[c]++;
            last[c] = i;
        }

        int top = 0;
        for (int c : count) top = Math.max(top, c);
        StringBuilder answer = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            int c = s.charAt(i) - 'a';
            if (count[c] == top && last[c] == i) answer.append(s.charAt(i));
        }
        return answer.toString();
    }
}
