class Solution {
    public String getSmallestString(int n, int k) {
        // Every letter is at least 'a', worth 1, so only k - n points are spare.
        char[] letters = new char[n];
        Arrays.fill(letters, 'a');
        int spare = k - n;
        for (int i = n - 1; i >= 0; i--) {
            int add = Math.min(25, spare);
            letters[i] = (char) ('a' + add);
            spare -= add;
        }
        return new String(letters);
    }
}
