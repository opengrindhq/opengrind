import java.util.HashSet;
import java.util.Set;

class Solution {
    public int minimumPossibleSum(int n, int target) {
        final long MOD = 1_000_000_007L;
        Set<Long> taken = new HashSet<>();
        long total = 0;
        long value = 1;
        while (taken.size() < n) {
            long partner = target - value;
            if (!taken.contains(partner)) {  // nothing kept so far makes the target with this value
                taken.add(value);
                total += value;
            }
            value++;
        }
        return (int) (total % MOD);
    }
}
