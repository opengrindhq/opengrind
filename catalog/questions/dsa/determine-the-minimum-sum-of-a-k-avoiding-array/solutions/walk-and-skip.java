import java.util.HashSet;
import java.util.Set;

class Solution {
    public int minimumSum(int n, int k) {
        Set<Integer> taken = new HashSet<>();
        int total = 0;
        int need = n;
        int x = 1;
        while (need > 0) {
            int partner = k - x; // the only number that adds up to k with x
            if (!taken.contains(partner)) {
                taken.add(x);
                total += x;
                need--;
            }
            x++;
        }
        return total;
    }
}
