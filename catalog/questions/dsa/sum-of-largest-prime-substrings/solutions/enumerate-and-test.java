class Solution {
    private boolean isPrime(long n) {
        if (n < 2) return false;
        for (long i = 2; i * i <= n; i++) {
            if (n % i == 0) return false;
        }
        return true;
    }

    public long sumLargestPrimes(String s) {
        Set<Long> found = new HashSet<>();
        int n = s.length();
        for (int i = 0; i < n; i++) {
            long value = 0;
            for (int j = i; j < n; j++) {
                value = value * 10 + (s.charAt(j) - '0');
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
