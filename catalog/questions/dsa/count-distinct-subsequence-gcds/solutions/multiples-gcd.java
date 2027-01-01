import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countDistinctGcds(int[] nums) {
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        boolean[] present = new boolean[top + 1];
        for (int x : nums) present[x] = true;
        int count = 0;
        for (int d = 1; d <= top; d++) {
            List<Integer> multiples = new ArrayList<>();
            // Step through d, 2d, 3d, ... and keep the ones that are in nums.
            for (int m = d; m <= top; m += d) {
                if (present[m]) multiples.add(m);
            }
            int g = 0; // stays 0 when there are none
            for (int m : multiples) g = gcd(g, m);
            if (g == d) count++;
        }
        return count;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
