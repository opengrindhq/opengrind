class Solution {
    public String getSmallestString(int n, int k) {
        // Every letter is at least 'a', worth 1, so only the points beyond that are free to place.
        char[] result = new char[n];
        Arrays.fill(result, 'a');
        int spare = k - n;
        for (int i = n - 1; i >= 0; i--) {
            int add = Math.min(25, spare);
            result[i] = (char) ('a' + add);
            spare -= add;
        }
        return new String(result);
    }
}
