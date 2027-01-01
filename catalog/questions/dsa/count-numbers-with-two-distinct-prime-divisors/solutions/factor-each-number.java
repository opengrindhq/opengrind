import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countTwoPrimeDivisors(int n) {
        int answer = 0;
        for (int k = 2; k <= n; k++) {
            List<Integer> primes = new ArrayList<>();
            int rest = k;
            for (int p = 2; p * p <= rest; p++) {
                if (rest % p == 0) {
                    primes.add(p);
                    while (rest % p == 0) rest /= p;
                }
            }
            // No smaller prime divides what is left, so it is prime too.
            if (rest > 1) primes.add(rest);
            if (primes.size() == 2) answer++;
        }
        return answer;
    }
}
