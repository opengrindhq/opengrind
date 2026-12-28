class Solution {
    public String transformString(String s, int k) {
        int n = s.length();
        int[] counts = new int[26];
        int end = Math.min(k, n);
        for (int i = 0; i < end; i++) counts[s.charAt(i) - 'a']++;
        StringBuilder out = new StringBuilder();
        while (out.length() < n) {
            int j = 0;
            while (counts[j] == 0) j++;
            char letter = (char) ('a' + j);
            counts[j]--;
            out.append(letter);
            if (end < n) {
                char joined = s.charAt(end);
                counts[joined - 'a']++;
                end++;
            }
        }
        return out.toString();
    }
}
