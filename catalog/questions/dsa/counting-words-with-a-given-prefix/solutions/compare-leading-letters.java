class Solution {
    public int prefixCount(String[] words, String pref) {
        int m = pref.length();
        int count = 0;
        for (int i = 0; i < words.length; i++) {
            String w = words[i];
            // substring throws past the end, so a word shorter than pref gives all its letters.
            String lead = w.substring(0, Math.min(m, w.length()));
            if (lead.equals(pref)) count++;
        }
        return count;
    }
}
