class Solution {
    public long countLuckyNumbers(long l, long r) {
        long count = 0;
        for (long x = l; x <= r; x++) {
            long root = (long) Math.sqrt((double) x);
            long remainder = x % root;
            if (remainder == 0) count++;
        }
        return count;
    }
}
