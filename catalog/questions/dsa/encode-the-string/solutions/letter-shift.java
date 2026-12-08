class Solution {
    public String encodeString(String s) {
        char[] out = s.toCharArray();
        for (int i = 0; i < out.length; i++) {
            char c = out[i];
            int pos = c - 'a';
            boolean vowel = c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
            pos = vowel ? (pos + 1) % 26 : (pos + 25) % 26;
            out[i] = (char) ('a' + pos);
        }
        return new String(out);
    }
}
