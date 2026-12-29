class Solution {
    public int wordCount(String[] startWords, String[] targetWords) {
        Set<String> starts = new HashSet<>();
        for (String word : startWords) {
            starts.add(sortLetters(word));
        }
        int count = 0;
        for (String word : targetWords) {
            for (int i = 0; i < word.length(); i++) {
                String left = word.substring(0, i) + word.substring(i + 1);
                String rest = sortLetters(left);
                if (starts.contains(rest)) {
                    count++;
                    break;
                }
            }
        }
        return count;
    }

    private String sortLetters(String word) {
        char[] letters = word.toCharArray();
        Arrays.sort(letters);
        return new String(letters);
    }
}
