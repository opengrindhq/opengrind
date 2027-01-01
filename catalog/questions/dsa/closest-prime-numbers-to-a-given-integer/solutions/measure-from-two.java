class Solution {
    private boolean isPrime(int x) {
        if (x < 2) return false;
        for (long i = 2; i * i <= x; i++) {
            if (x % i == 0) return false;
        }
        return true;
    }

    public List<Integer> closestPrimes(int n) {
        List<Integer> closest = new ArrayList<>();
        int best = n + 1; // farther from n than 2 can be
        int x = 2;
        while (x - n <= best) { // past n, a number farther than the best can't win
            int gap = Math.abs(x - n);
            boolean prime = isPrime(x);
            if (prime && gap < best) {
                closest.clear();
                closest.add(x);
                best = gap;
            } else if (prime) {
                closest.add(x);
            }
            x++;
        }
        return closest;
    }
}
