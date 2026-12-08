class Solution {
    public int appendCharacters(String s, String t) {
        int matched = 0;  // how many letters of t are already matched, in order
        for (int i = 0; i < s.length(); i++) {
            if (matched < t.length() && s.charAt(i) == t.charAt(matched)) matched++;
        }
        return t.length() - matched;
    }
}
