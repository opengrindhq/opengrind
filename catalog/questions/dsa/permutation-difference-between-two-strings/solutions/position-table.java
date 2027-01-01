class Solution {
    public int findPermutationDifference(String s, String t) {
        int[] position = new int[26];
        for (int j = 0; j < t.length(); j++) {
            position[t.charAt(j) - 'a'] = j;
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
