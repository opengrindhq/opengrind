class Solution {
    public long countOddSubstrings(String s, int k) {
        int n = s.length();
        long ans = 0;
        for (int start = 0; start < n; start++) {
            int[] counts = new int[5]; // how many times each letter appears in the substring
            int odd = 0;               // how many of those counts are odd
            for (int end = start; end < n; end++) {
                int letter = s.charAt(end) - 'a';
                counts[letter]++;
                odd += counts[letter] % 2 == 1 ? 1 : -1;
                if (odd == k) ans++;
            }
        }
        return ans;
    }
}
