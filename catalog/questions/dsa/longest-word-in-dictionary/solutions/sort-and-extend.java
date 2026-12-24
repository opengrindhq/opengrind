class Solution {
    public String longestWord(String[] words) {
        String[] ordered = words.clone();
        Arrays.sort(ordered);  // every prefix now comes before the words that extend it
        Set<String> buildable = new HashSet<>();
        String best = "";
        for (String word : ordered) {
            String shorter = word.substring(0, word.length() - 1);
            if (word.length() == 1 || buildable.contains(shorter)) {
                buildable.add(word);
                if (word.length() > best.length()) best = word;
            }
        }
        return best;
    }
}
