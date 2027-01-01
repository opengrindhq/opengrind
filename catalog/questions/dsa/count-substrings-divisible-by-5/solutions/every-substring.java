class Solution {
    public long countDivisibleByFive(String s) {
        int n = s.length();
        long total = 0;
        for (int start = 0; start < n; start++) {
            int rest = 0;
            for (int end = start; end < n; end++) {
                int digit = s.charAt(end) - '0';
                int value = rest * 10 + digit; // same remainder as the whole substring
                rest = value % 5;
                if (rest == 0) total += 1;
            }
        }
        return total;
    }
}
