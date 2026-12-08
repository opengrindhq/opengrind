class Solution {
    public long beautifulSubstrings(String s, int k) {
        // The smallest r with r * r a multiple of k: a vowel count is a multiple of k's root exactly when its square is.
        long root = 1;
        while (root * root % k != 0) root++;
        int n = s.length();
        HashMap<Long, Long> seen = new HashMap<>();
        seen.put((long) n * root, 1L);
        long vowels = 0, balance = 0, total = 0;
        for (char ch : s.toCharArray()) {
            if ("aeiou".indexOf(ch) >= 0) {
                vowels++;
                balance++;
            } else {
                balance--;
            }
            long key = (balance + n) * root + vowels % root;
            long before = seen.getOrDefault(key, 0L);
            total += before;
            seen.put(key, before + 1);
        }
        return total;
    }
}
