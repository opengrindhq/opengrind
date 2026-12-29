class Solution {
    public int similarPairs(String[] words) {
        Map<Integer, Integer> seen = new HashMap<>();  // letters -> how many earlier words use exactly those letters
        int pairs = 0;
        for (String word : words) {
            // One bit for each letter the word uses: a is bit 0, z is bit 25.
            int letters = 0;
            for (int k = 0; k < word.length(); k++) {
                letters |= 1 << (word.charAt(k) - 'a');
            }
            int before = seen.getOrDefault(letters, 0);
            pairs += before;
            seen.put(letters, before + 1);
        }
        return pairs;
    }
}
