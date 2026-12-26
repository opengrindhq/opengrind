import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minOperations(int[] nums) {
        int n = nums.length;
        List<Integer> starts = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            int covering = 0;
            for (int s : starts) {
                if (s <= i && i <= s + 2) covering++;
            }
            int reads = (nums[i] + covering) % 2;
            if (reads == 0) {
                if (i + 2 >= n) return -1;
                starts.add(i);
            }
        }
        return starts.size();
    }
}
