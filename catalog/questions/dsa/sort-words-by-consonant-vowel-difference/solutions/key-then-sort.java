class Solution {
    public List<String> sortWords(String sentence) {
        List<String> words = new ArrayList<>(Arrays.asList(sentence.split(" ")));
        words.sort((a, b) -> {
            int ka = gapKey(a), kb = gapKey(b);
            if (ka != kb) return Integer.compare(ka, kb);
            return a.compareTo(b);
        });
        return words;
    }

    private static int gapKey(String word) {
        int vowels = 0;
        for (char ch : word.toCharArray()) {
            if ("aeiou".indexOf(ch) >= 0) vowels++;
        }
        return Math.abs(word.length() - 2 * vowels);
    }
}
