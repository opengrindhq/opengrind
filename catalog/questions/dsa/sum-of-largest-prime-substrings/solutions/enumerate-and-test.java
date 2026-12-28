class Solution {
    private boolean isPrime(long value) {
        if (value < 2) return false;
        for (long d = 2; d * d <= value; d++) {
            if (value % d == 0) return false;
        }
        return true;
    }

    public long sumLargestPrimes(String s) {
        Set<Long> found = new HashSet<>();
        int n = s.length();
        for (int start = 0; start < n; start++) {
            long value = 0;
            for (int end = start; end < n; end++) {
                int digit = s.charAt(end) - '0';
                value = value * 10 + digit;
                if (!found.contains(value) && isPrime(value)) found.add(value);
            }
        }
        List<Long> top = new ArrayList<>(found);
        top.sort(Collections.reverseOrder());
        long total = 0;
        for (int k = 0; k < 3 && k < top.size(); k++) total += top.get(k);
        return total;
    }
}
