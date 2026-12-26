class WordFilter {
    private final String[] words;

    public WordFilter(String[] words) {
        this.words = words;
    }

    public int f(String pref, String suff) {
        int best = -1;
        for (int i = 0; i < words.length; i++) {
            String w = words[i];
            boolean starts = w.startsWith(pref);
            boolean ends = w.endsWith(suff);
            if (starts && ends) {
                best = i; // words come in index order, so a later fit is a larger index
            }
        }
        return best;
    }
}
