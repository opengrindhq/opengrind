import java.util.ArrayList;
import java.util.List;

class Solution {
    public int sumFourDivisors(int[] nums) {
        int total = 0;
        for (int value : nums) {
            List<Integer> divisors = new ArrayList<>();
            for (int d = 1; d <= value; d++) {
                if (value % d == 0) divisors.add(d);
            }
            int divisorSum = 0;
            for (int d : divisors) divisorSum += d;
            if (divisors.size() == 4) total += divisorSum;
        }
        return total;
    }
}
