class Solution {
    public boolean isCircularSentence(String sentence) {
        // The wrap-around link between the last and first letters is not beside a space.
        if (sentence.charAt(0) != sentence.charAt(sentence.length() - 1)) return false;
        // The sentence has no leading or trailing spaces, so every space has a letter on each side.
        for (int i = 0; i < sentence.length(); i++) {
            if (sentence.charAt(i) == ' ' && sentence.charAt(i - 1) != sentence.charAt(i + 1)) return false;
        }
        return true;
    }
}
