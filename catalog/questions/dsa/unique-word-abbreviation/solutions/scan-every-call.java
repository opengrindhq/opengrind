class ValidWordAbbr {
    private final String[] words;

    private static String abbreviate(String word) {
        if (word.length() <= 2) return word;
        return word.charAt(0) + Integer.toString(word.length() - 2) + word.charAt(word.length() - 1);
    }

    public ValidWordAbbr(String[] dictionary) {
        words = dictionary.clone();
    }

    public boolean isUnique(String word) {
        String target = abbreviate(word);
        for (String w : words) {
            String key = abbreviate(w);
            if (key.equals(target) && !w.equals(word)) return false;
        }
        return true;
    }
}
