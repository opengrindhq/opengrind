class Solution {
    public int wordCount(String[] startWords, String[] targetWords) {
        Set<Integer> starts = new HashSet<>();
        for (String word : startWords) {
            int mask = letterMask(word);
            starts.add(mask);
        }
        int count = 0;
        for (String word : targetWords) {
            int mask = letterMask(word);
            for (int i = 0; i < word.length(); i++) {
                char ch = word.charAt(i);
                int bit = 1 << (ch - 'a');
                int rest = mask ^ bit;
                if (starts.contains(rest)) {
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
