class Solution {
    public int wordCount(String[] startWords, String[] targetWords) {
        Set<Integer> starts = new HashSet<>();
        for (String word : startWords) {
            starts.add(letterMask(word));
        }
        int count = 0;
        for (String word : targetWords) {
            int mask = letterMask(word);
            for (int i = 0; i < word.length(); i++) {
                if (starts.contains(mask ^ (1 << (word.charAt(i) - 'a')))) {
                    count++;
                    break;
                }
            }
        }
        return count;
    }

    private int letterMask(String word) {
        int mask = 0;
        for (int i = 0; i < word.length(); i++) {
            mask |= 1 << (word.charAt(i) - 'a');
        }
        return mask;
    }
}
