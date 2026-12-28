class Solution {
    public long countOddSubstrings(String s, int k) {
        List<Integer> masks = new ArrayList<>(); // every set of exactly k letters
        for (int m = 0; m < 32; m++) {
            if (Integer.bitCount(m) == k) masks.add(m);
        }
        long[] seen = new long[32]; // how many times each running set of odd letters came up
        seen[0] = 1;                // the empty start: no letter read, none odd
        int cur = 0;                // one bit per letter: 1 when its count so far is odd
        long ans = 0;
        for (char ch : s.toCharArray()) {
            cur ^= 1 << (ch - 'a');
            long found = 0; // earlier sets that differ from this one in exactly k letters
            for (int m : masks) found += seen[cur ^ m];
            ans += found;
            seen[cur]++;
        }
        return ans;
    }
}
