class Solution {
    public int minimumLengthEncoding(String[] words) {
        Set<String> alive = new HashSet<>(Arrays.asList(words));
        for (String word : words) {
            // Every shorter ending of a word is already written inside it, so it needs no spot of its own.
            for (int start = 1; start < word.length(); start++) {
                String ending = word.substring(start);
                alive.remove(ending);
            }
        }
        int total = 0;
        for (String word : alive) {
            total += word.length() + 1;
        }
        return total;
    }
}
