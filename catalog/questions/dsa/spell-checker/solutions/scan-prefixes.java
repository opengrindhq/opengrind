class Solution {
    public List<String> spellChecker(String[] dictionary, String query) {
        if (Arrays.asList(dictionary).contains(query)) return new ArrayList<>();
        for (int length = query.length(); length > 0; length--) {
            String prefix = query.substring(0, length);
            List<String> found = new ArrayList<>();
            for (String word : dictionary) {
                boolean matches = word.startsWith(prefix);
                if (matches) found.add(word);
            }
            if (!found.isEmpty()) return found;
        }
        return new ArrayList<>();
    }
}
