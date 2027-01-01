class Solution {
    public int countNiceSequences(int[] arr) {
        final long MOD = 1000000007L;
        int n = arr.length;
        boolean[] isPrime = new boolean[n + 1];
        Arrays.fill(isPrime, true);
        List<Integer> primes = new ArrayList<>();
        for (int i = 2; i <= n; i++) {
            if (!isPrime[i]) continue;
            primes.add(i);
            for (long j = (long) i * i; j <= n; j += i) isPrime[(int) j] = false;
        }

        // known[position] is the value a power of a prime must hold, or -1 while it is free.
        int[] known = new int[n + 1];
        Arrays.fill(known, -1);
        for (int m = 1; m <= n; m++) {
            int entry = arr[m - 1];
            if (entry == -1) continue;
            if (entry < 0 || entry >= m) return 0;
            for (int factor : primes) {
                if (factor > m) break;
                long power = factor;
                while (m % power == 0) {
                    int position = (int) power;
                    int before = known[position];
                    int needed = entry % position;
                    if (before != -1 && before != needed) return 0;
                    known[position] = needed;
                    power *= factor;
                }
            }
        }

        long result = 1;
        for (int p : primes) {
            int[] ways = {1};
            int previous = 1;
            long power = p;
            while (power <= n) {
                int position = (int) power;
                int[] row = new int[position];
                for (int value = 0; value < position; value++) {
                    if (known[position] == -1 || known[position] == value) row[value] = ways[value % previous];
                }
                ways = row;
                previous = position;
                power *= p;
            }
            long choices = 0;
            for (int way : ways) choices += way;
            result = result * choices % MOD;
        }
        return (int) result;
    }
}
