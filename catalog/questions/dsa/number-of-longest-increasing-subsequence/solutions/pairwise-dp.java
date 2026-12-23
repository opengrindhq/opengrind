import java.util.*;

class Solution {
    public int countLongestIncreasing(int[] nums) {
        int n = nums.length;
        int[] length = new int[n]; // the longest rising run that ends at each position
        long[] ways = new long[n]; // how many runs of that length end there
        int best = 0;
        for (int i = 0; i < n; i++) {
            length[i] = 1;
            ways[i] = 1;
            List<Integer> before = new ArrayList<>(); // positions that can come just before i in a longest run ending at i
            for (int j = 0; j < i; j++) {
                if (nums[j] < nums[i]) {
                    if (length[j] + 1 > length[i]) {
                        length[i] = length[j] + 1;
                        before.clear();
                        before.add(j);
                    } else if (length[j] + 1 == length[i]) {
                        before.add(j);
                    }
                }
            }
            if (!before.isEmpty()) {
                ways[i] = 0;
                for (int j : before) ways[i] += ways[j];
            }
            best = Math.max(best, length[i]);
        }
        long total = 0;
        for (int i = 0; i < n; i++) {
            if (length[i] == best) total += ways[i];
        }
        return (int) total;
    }
}
