class Solution {
    public long wonderfulSubstrings(String word) {
        int[] seen = new int[1024]; // how many times each running set of odd letters came up
        seen[0] = 1; // the empty start, before the first letter
        int mask = 0; // one bit per letter: 1 when its count so far is odd
        long total = 0;
        for (int i = 0; i < word.length(); i++) {
            char ch = word.charAt(i);
            mask ^= 1 << (ch - 'a');
            int same = seen[mask]; // starts that leave no odd letter
            int one_apart = 0; // starts that leave exactly one odd letter
            for (int bit = 0; bit < 10; bit++) {
                one_apart += seen[mask ^ (1 << bit)];
            }
            total += same + one_apart;
            seen[mask]++;
        }
        return total;
    }
}
