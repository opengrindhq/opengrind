import java.util.HashMap;

class Solution {
    public int destroyTargets(int[] nums, int space) {
        // Targets reached by one seed all leave the same remainder when divided by the step size.
        HashMap<Integer, Integer> size = new HashMap<>();
        for (int v : nums) {
            int r = v % space;
            int count = size.getOrDefault(r, 0) + 1;
            size.put(r, count);
        }
        int largest = 0;
        for (int groupSize : size.values()) largest = Math.max(largest, groupSize);
        // Only the smallest value in a largest group reaches the whole group.
        int answer = -1;
        for (int v : nums) {
            int r = v % space;
            int count = size.get(r);
            if (count == largest && (answer == -1 || v < answer)) answer = v;
        }
        return answer;
    }
}
