import java.math.BigInteger;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public int maxNiceDivisors(int primeFactors) {
        final BigInteger mod = BigInteger.valueOf(1_000_000_007L);
        // best[b] is the true count for b prime factors, with no remainder taken, so counts can be compared.
        // With none left to share there is one way to go on: stop.
        List<BigInteger> best = new ArrayList<>();
        best.add(BigInteger.ONE);
        for (int budget = 1; budget <= primeFactors; budget++) {
            // The first prime takes `power` of the factors. The other primes share what is left: their best is rest.
            List<BigInteger> counts = new ArrayList<>();
            for (int power = 1; power <= budget; power++) {
                BigInteger rest = best.get(budget - power);
                counts.add(rest.multiply(BigInteger.valueOf(power)));
            }
            BigInteger most = Collections.max(counts);
            best.add(most);
        }
        return best.get(primeFactors).mod(mod).intValue();
    }
}
