class Solution {
    public long countDivisibleByFive(String s) {
        long total = 0;
        for (int end = 0; end < s.length(); end++) {
            char digit = s.charAt(end);
            int starts = end + 1; // a substring ending here can start at 0, 1, ..., end
            if (digit == '0' || digit == '5') total += starts;
        }
        return total;
    }
}
