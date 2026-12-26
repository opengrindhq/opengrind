class Solution {
    public int minimumLength(String s) {
        int[] count = new int[26];
        for (int i = 0; i < s.length(); i++) {
            count[s.charAt(i) - 'a']++;
        }
        int total = 0;
        for (int c : count) {
            // An odd count ends at one copy, an even count at two.
            if (c > 0) {
                total += (c % 2 == 1) ? 1 : 2;
            }
        }
        return total;
    }
}
