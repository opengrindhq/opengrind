class Solution {
    public boolean canConstruct(String s, int k) {
        boolean[] odd = new boolean[26];
        int oddCount = 0;
        for (int i = 0; i < s.length(); i++) {
            int letter = s.charAt(i) - 'a';
            odd[letter] = !odd[letter];
            oddCount += odd[letter] ? 1 : -1;
        }
        int fewest = oddCount;  // each palindrome has room for one letter without a partner
        int most = s.length();  // each palindrome needs at least one letter
        return fewest <= k && k <= most;
    }
}
