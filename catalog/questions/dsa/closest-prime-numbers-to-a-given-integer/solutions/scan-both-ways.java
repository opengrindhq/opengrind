class Solution {
    private boolean isPrime(int x) {
        if (x < 2) return false;
        for (long i = 2; i * i <= x; i++) {
            if (x % i == 0) return false;
        }
        return true;
    }

    public List<Integer> closestPrimes(int n) {
        if (isPrime(n)) return Arrays.asList(n);
        int low = n - 1;
        while (low >= 2 && !isPrime(low)) low--;
        int high = n + 1;
        while (!isPrime(high)) high++;
        if (low < 2) return Arrays.asList(high);
        int down = n - low, up = high - n;
        if (down < up) return Arrays.asList(low);
        if (up < down) return Arrays.asList(high);
        return Arrays.asList(low, high);
    }
}
