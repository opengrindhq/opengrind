import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;

class Solution {
    public boolean primeSubOperation(int[] nums) {
        int max = 1000;
        boolean[] isPrime = new boolean[max + 1];
        Arrays.fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;
        for (int i = 2; i * i <= max; i++) {
            if (isPrime[i]) {
                for (int j = i * i; j <= max; j += i) {
                    isPrime[j] = false;
                }
            }
        }
        List<Integer> primes = new ArrayList<>();
        for (int i = 2; i <= max; i++) {
            if (isPrime[i]) primes.add(i);
        }

        int prev = 0;
        for (int x : nums) {
            int target = x - prev;
            int idx = Collections.binarySearch(primes, target);
            if (idx < 0) {
                idx = -idx - 2;
            } else {
                idx = idx - 1;
            }
            if (idx >= 0) {
                x -= primes.get(idx);
            }
            if (x <= prev) return false;
            prev = x;
        }
        return true;
    }
}
