class Solution {
    public String sortString(String s) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) counts[ch - 'a']++;
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 26; i++) {
            for (int k = 0; k < counts[i]; k++) sb.append((char) ('a' + i));
        }
        return sb.toString();
    }
}
