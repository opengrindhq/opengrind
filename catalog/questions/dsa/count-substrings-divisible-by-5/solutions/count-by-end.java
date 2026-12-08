class Solution {
    public long countDivisibleByFive(String s) {
        long total = 0;
        for (int j = 0; j < s.length(); j++) {
            char c = s.charAt(j);
            if (c == '0' || c == '5') total += j + 1;
        }
        return total;
    }
}
