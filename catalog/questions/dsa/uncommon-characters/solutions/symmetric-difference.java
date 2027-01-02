class Solution {
    public String uncommonCharacters(String s1, String s2) {
        boolean[] in1 = new boolean[26];
        boolean[] in2 = new boolean[26];
        for (char letter : s1.toCharArray()) in1[letter - 'a'] = true;
        for (char letter : s2.toCharArray()) in2[letter - 'a'] = true;
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < 26; i++) {
            if (in1[i] != in2[i]) result.append((char) ('a' + i));
        }
        return result.toString();
    }
}
