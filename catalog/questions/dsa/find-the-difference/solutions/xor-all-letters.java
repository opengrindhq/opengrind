class Solution {
    public char findTheDifference(String s, String t) {
        // A letter that appears in both strings cancels itself out under XOR, leaving only the extra letter.
        int acc = 0;
        for (char c : s.toCharArray()) acc ^= c;
        for (char c : t.toCharArray()) acc ^= c;
        return (char) acc;
    }
}
