class Solution {
    public int lexicographicRank(String s) {
        int n = s.length();
        long[] fact = new long[n + 1];  // fact[k]: how many ways k letters can be ordered
        fact[0] = 1;
        for (int k = 1; k <= n; k++) {
            long fewer = fact[k - 1];
            fact[k] = k * fewer;  // any of the k letters first, then the others in any order
        }
        long before = 0;
        for (int i = 0; i < n; i++) {
            char letter = s.charAt(i);
            int smaller = 0;
            for (int j = i + 1; j < n; j++) {
                if (s.charAt(j) < letter) smaller++;
            }
            long orders = fact[n - 1 - i];
            long added = smaller * orders;  // each smaller letter here, then the rest in any order
            before += added;
        }
        return (int) (before + 1);
    }
}
