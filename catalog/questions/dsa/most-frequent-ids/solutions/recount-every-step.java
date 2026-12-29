import java.util.HashMap;
import java.util.Map;

class Solution {
    public long[] mostFrequentIDs(int[] nums, int[] freq) {
        Map<Integer, Long> count = new HashMap<>(); // count.get(id) is how many copies of that ID there are now
        long[] answer = new long[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i], f = freq[i];
            count.merge(x, (long) f, Long::sum);
            long largest = 0;
            for (long copies : count.values()) { // reads every count again
                largest = Math.max(largest, copies);
            }
            answer[i] = largest;
        }
        return answer;
    }
}
