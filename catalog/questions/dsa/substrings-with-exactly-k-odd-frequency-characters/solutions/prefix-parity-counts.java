class Solution {
    public long countOddSubstrings(String s, int k) {
        List<Integer> masks = new ArrayList<>();
        for (int m = 0; m < 32; m++) {
            if (Integer.bitCount(m) == k) masks.add(m);
        }
        long[] seen = new long[32];
        seen[0] = 1;
        int cur = 0;
        long ans = 0;
        for (char ch : s.toCharArray()) {
            cur ^= 1 << (ch - 'a');
            for (int m : masks) ans += seen[cur ^ m];
            seen[cur]++;
        }
        return ans;
    }
}
