class Solution {
    public int distinctPrimeFactors(int[] nums) {
        Set<Integer> primes = new HashSet<>();
        for (int value : nums) {
            int left = value;
            List<Integer> pieces = new ArrayList<>();
            int divisor = 2;
            while (left > 1) {
                if (left % divisor == 0) {
                    pieces.add(divisor);
                    left /= divisor;
                } else {
                    divisor++;
                }
            }
            primes.addAll(pieces);
        }
        return primes.size();
    }
}
