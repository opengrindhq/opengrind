class Solution {
    public String stripSuffixes(String text) {
        String[] endings = {"ing", "ed", "ly"};
        String[] words = text.split(" ", -1);
        String[] out = new String[words.length];
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            String kept = word;
            for (String ending : endings) {
                int before = word.length() - ending.length(); // letters in front of the ending
                if (before > 0 && word.endsWith(ending)) {
                    kept = word.substring(0, before);
                    break;
                }
            }
            out[i] = kept;
        }
        return String.join(" ", out);
    }
}
