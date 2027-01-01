class Solution {
    public long countEqualEnds(long low, long high) {
        long count = 0;
        for (long x = low; x <= high; x++) {
            String s = Long.toString(x);
            if (s.charAt(0) == s.charAt(s.length() - 1)) count += 1;
        }
        return count;
    }
}
