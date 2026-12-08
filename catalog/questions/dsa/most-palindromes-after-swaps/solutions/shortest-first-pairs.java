class Solution {
    public int maxPalindromesAfterOperations(String[] words) {
        int[] letters = new int[26];
        int[] lengths = new int[words.length];
        for (int i = 0; i < words.length; i++) {
            lengths[i] = words[i].length();
            for (char c : words[i].toCharArray()) {
                letters[c - 'a']++;
            }
        }
        long pairs = 0;
        for (int count : letters) {
            pairs += count / 2;
        }
        Arrays.sort(lengths);
        int best = 0;
        for (int length : lengths) {
            if (length / 2 > pairs) {
                break;
            }
            pairs -= length / 2;
            best++;
        }
        return best;
    }
}
