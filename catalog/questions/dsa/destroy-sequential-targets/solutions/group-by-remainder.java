import java.util.HashMap;

class Solution {
    public int destroyTargets(int[] nums, int space) {
        // Targets reached by one seed all leave the same remainder when divided by the step size.
        HashMap<Integer, Integer> size = new HashMap<>();
        for (int v : nums) size.merge(v % space, 1, Integer::sum);
        int largest = 0;
        for (int count : size.values()) largest = Math.max(largest, count);
        // Only the smallest target in a largest group reaches the whole group.
        int answer = -1;
        for (int v : nums) {
            if (size.get(v % space) == largest && (answer == -1 || v < answer)) answer = v;
        }
        return answer;
    }
}
