class ValidWordAbbr {
    private final Map<String, Set<String>> wordsByAbbr = new HashMap<>();

    private static String abbreviate(String word) {
        if (word.length() <= 2) return word;
        return word.charAt(0) + Integer.toString(word.length() - 2) + word.charAt(word.length() - 1);
    }

    public ValidWordAbbr(String[] dictionary) {
        for (String w : dictionary) {
            String key = abbreviate(w);
            wordsByAbbr.computeIfAbsent(key, k -> new HashSet<>()).add(w);
        }
    }

    public boolean isUnique(String word) {
        String key = abbreviate(word);
        Set<String> group = wordsByAbbr.get(key);
        return group == null || (group.size() == 1 && group.contains(word));
    }
}
