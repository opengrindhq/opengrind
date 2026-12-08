class Solution {
    public boolean canConstruct(String s, int k) {
        boolean[] odd = new boolean[26];
        int oddCount = 0;
        for (char ch : s.toCharArray()) {
            int letter = ch - 'a';
            odd[letter] = !odd[letter];
            oddCount += odd[letter] ? 1 : -1;
        }
        return oddCount <= k && k <= s.length();
    }
}
