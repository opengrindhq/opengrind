class Solution {
    public String longestWord(String[] words) {
        List<String> list = Arrays.asList(words);
        String best = "";
        for (String word : words) {
            List<String> prefixes = new ArrayList<>();
            for (int k = 1; k < word.length(); k++) prefixes.add(word.substring(0, k));
            boolean built = true;
            for (String prefix : prefixes) {
                if (!list.contains(prefix)) {
                    built = false;
                    break;
                }
            }
            if (built && (word.length() > best.length()
                    || (word.length() == best.length() && word.compareTo(best) < 0))) {
                best = word;
            }
        }
        return best;
    }
}
