class Solution {
    public String encodeString(String s) {
        char[] out = s.toCharArray();
        for (int i = 0; i < out.length; i++) {
            char ch = out[i];
            int place = ch - 'a';
            boolean vowel = ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u';
            int moved = vowel ? (place + 1) % 26 : (place + 25) % 26;
            out[i] = (char) ('a' + moved);
        }
        return new String(out);
    }
}
