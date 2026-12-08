class Solution {
    public String uncommonCharacters(String s1, String s2) {
        boolean[] in1 = new boolean[26];
        boolean[] in2 = new boolean[26];
        for (char c : s1.toCharArray()) in1[c - 'a'] = true;
        for (char c : s2.toCharArray()) in2[c - 'a'] = true;
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < 26; i++) {
            if (in1[i] != in2[i]) result.append((char) ('a' + i));
        }
        return result.toString();
    }
}
