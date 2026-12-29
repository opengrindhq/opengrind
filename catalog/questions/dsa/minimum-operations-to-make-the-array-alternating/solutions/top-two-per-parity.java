import java.util.HashMap;
import java.util.Map;

class Solution {
    public int minimumOperations(int[] nums) {
        int n = nums.length;
        int[] sizes = {(n + 1) / 2, n / 2};
        // The two most common values at each parity, and how often each occurs. Missing slots hold -1 and 0.
        int[][] topValue = new int[2][2];
        int[][] topCount = new int[2][2];
        for (int p = 0; p < 2; p++) {
            topValue[p][0] = -1;
            topValue[p][1] = -1;
            Map<Integer, Integer> counts = new HashMap<>();
            for (int i = p; i < n; i += 2) counts.merge(nums[i], 1, Integer::sum);
            for (Map.Entry<Integer, Integer> e : counts.entrySet()) {
                int value = e.getKey(), count = e.getValue();
                if (count > topCount[p][0]) {
                    topValue[p][1] = topValue[p][0];
                    topCount[p][1] = topCount[p][0];
                    topValue[p][0] = value;
                    topCount[p][0] = count;
                } else if (count > topCount[p][1]) {
                    topValue[p][1] = value;
                    topCount[p][1] = count;
                }
            }
        }
        int result = n;
        for (int a = 0; a < 2; a++) {
            for (int b = 0; b < 2; b++) {
                int evenChanges = sizes[0] - topCount[0][a];
                int oddChanges = sizes[1] - topCount[1][b];
                int changes = evenChanges + oddChanges;
                if (topValue[0][a] != topValue[1][b]) result = Math.min(result, changes);
            }
        }
        return result;
    }
}
