import java.util.HashSet;
import java.util.Set;

class Solution {
    public long distinctAfterZeroRemoval(long n) {
        Set<Long> seen = new HashSet<>();
        for (long x = 1; x <= n; x++) {
            long result = Long.parseLong(Long.toString(x).replace("0", ""));
            seen.add(result);
        }
        return seen.size();
    }
}
