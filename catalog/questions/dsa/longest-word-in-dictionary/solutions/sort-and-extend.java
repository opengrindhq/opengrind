class Solution {
    public String longestWord(String[] words) {
        String[] sorted = words.clone();
        Arrays.sort(sorted);
        Set<String> buildable = new HashSet<>();
        String best = "";
        for (String word : sorted) {
            if (word.length() == 1 || buildable.contains(word.substring(0, word.length() - 1))) {
                buildable.add(word);
                if (word.length() > best.length()) best = word;
            }
        }
        return best;
    }
}
