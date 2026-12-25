import java.util.HashSet;
import java.util.Set;

class Solution {
    public int findPoisonedDuration(int[] timeSeries, int duration) {
        Set<Integer> poisoned = new HashSet<>();
        for (int start : timeSeries) {
            for (int second = start; second < start + duration; second++) {
                poisoned.add(second);
            }
        }
        return poisoned.size();
    }
}
