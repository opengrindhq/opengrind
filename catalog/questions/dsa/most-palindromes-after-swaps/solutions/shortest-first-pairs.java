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
            int made = count / 2;
            pairs += made;
        }
        Arrays.sort(lengths);
        long left = pairs;
        int best = 0;
        for (int length : lengths) {
            int need = length / 2;  // the middle letter of an odd length needs no partner
            if (need > left) {
                break;  // every later word needs at least as many
            }
            left -= need;
            best++;
        }
        return best;
    }
}
