class Solution {
    public long beautifulSubstrings(String s, int k) {
        // The smallest number whose square is a multiple of k. v * v is a multiple of k exactly when v is a multiple of it.
        long root = 1;
        while (root * root % k != 0) root++;
        int n = s.length();
        // One number holds the balance and the remainder. Adding n keeps the balance from going below zero.
        HashMap<Long, Long> seen = new HashMap<>();
        seen.put(n * root, 1L);
        long vowels = 0, balance = 0, count = 0;
        for (char ch : s.toCharArray()) {
            if ("aeiou".indexOf(ch) >= 0) {
                vowels++;
                balance++;
            } else {
                balance--;
            }
            long remainder = vowels % root;
            long key = (balance + n) * root + remainder;
            long found = seen.getOrDefault(key, 0L);
            count += found;
            seen.put(key, found + 1);
        }
        return count;
    }
}
