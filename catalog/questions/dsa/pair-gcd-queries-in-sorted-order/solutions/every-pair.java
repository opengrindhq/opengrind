import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public int[] gcdValues(int[] nums, long[] queries) {
        int n = nums.length;
        List<Integer> ordered = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int g = gcd(nums[i], nums[j]);
                ordered.add(g);
            }
        }
        Collections.sort(ordered);
        int[] answer = new int[queries.length];
        for (int k = 0; k < queries.length; k++) answer[k] = ordered.get((int) queries[k]);
        return answer;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int left = a % b;
            a = b;
            b = left;
        }
        return a;
    }
}
