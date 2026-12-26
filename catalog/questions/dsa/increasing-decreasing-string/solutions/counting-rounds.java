class Solution {
    public String sortString(String s) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) counts[s.charAt(i) - 'a']++;
        StringBuilder result = new StringBuilder();
        while (result.length() < s.length()) {
            for (int i = 0; i < 26; i++) {
                if (counts[i] > 0) {
                    char letter = (char) ('a' + i);
                    result.append(letter);
                    counts[i]--;
                }
            }
            for (int i = 25; i >= 0; i--) {
                if (counts[i] > 0) {
                    char letter = (char) ('a' + i);
                    result.append(letter);
                    counts[i]--;
                }
            }
        }
        return result.toString();
    }
}
