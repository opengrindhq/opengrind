class Solution {
    public String stripSuffixes(String text) {
        String[] endings = {"ing", "ed", "ly"};
        String[] words = text.split(" ", -1);
        for (int i = 0; i < words.length; i++) {
            for (String ending : endings) {
                if (words[i].length() > ending.length() && words[i].endsWith(ending)) {
                    words[i] = words[i].substring(0, words[i].length() - ending.length());
                    break;
                }
            }
        }
        return String.join(" ", words);
    }
}
