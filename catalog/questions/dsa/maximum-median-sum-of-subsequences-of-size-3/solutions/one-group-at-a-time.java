import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public long maxMedianSum(int[] nums) {
        List<Integer> waiting = new ArrayList<>();
        for (int value : nums) {
            waiting.add(value);
        }
        long total = 0;
        int groups = nums.length / 3;
        for (int g = 0; g < groups; g++) {
            Integer large = Collections.max(waiting); // can never be a median, so it is spent as the partner
            waiting.remove(large); // an Integer removes by value, an int by position
            Integer median = Collections.max(waiting); // the best median still possible
            waiting.remove(median);
            Integer small = Collections.min(waiting); // the cheapest number to lose
            waiting.remove(small);
            total += median;
        }
        return total;
    }
}
