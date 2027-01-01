class Solution {
    public String makeSmallestPalindrome(String s) {
        String letters = "abcdefghijklmnopqrstuvwxyz";
        char[] chars = s.toCharArray();
        int n = chars.length;
        for (int i = 0; i < n / 2; i++) {
            int j = n - 1 - i;
            char left = chars[i], right = chars[j];
            int[] costs = new int[letters.length()];
            int pick = 0;
            for (int k = 0; k < letters.length(); k++) {
                char letter = letters.charAt(k);
                costs[k] = (letter != left ? 1 : 0) + (letter != right ? 1 : 0);
                if (costs[k] < costs[pick]) {
                    pick = k;
                }
            }
            chars[i] = letters.charAt(pick);
            chars[j] = letters.charAt(pick);
        }
        return new String(chars);
    }
}
