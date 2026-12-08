class Solution {
    public char nodeGender(long n, long k) {
        boolean flipped = false;
        for (long level = n; level > 1; level--) {
            if (k % 2 == 0) {
                flipped = !flipped;
            }
            k = (k + 1) / 2;
        }
        return flipped ? 'F' : 'M';
    }
}
