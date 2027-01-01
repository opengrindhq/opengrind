class Solution {
    public int findPermutationDifference(String s, String t) {
        int[] position = new int[26];
        for (int k = 0; k < t.length(); k++) {
            char letter = t.charAt(k);
            position[letter - 'a'] = k;
        }
        int total = 0;
        for (int i = 0; i < s.length(); i++) {
            int j = position[s.charAt(i) - 'a'];
            int gap = Math.abs(i - j);
            total += gap;
        }
        return total;
    }
}
