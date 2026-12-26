class Solution {
    public boolean isCircularSentence(String sentence) {
        // The wrap link joins the last word back to the first. No space marks it.
        char last = sentence.charAt(sentence.length() - 1), first = sentence.charAt(0);
        if (last != first) return false;
        // Every other link is at a space. The sentence never starts or ends with one, so both neighbours are letters.
        for (int i = 0; i < sentence.length(); i++) {
            if (sentence.charAt(i) == ' ') {
                char before = sentence.charAt(i - 1), after = sentence.charAt(i + 1);
                if (before != after) return false;
            }
        }
        return true;
    }
}
