import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countDistinctGcds(int[] nums) {
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        int count = 0;
        for (int d = 1; d <= top; d++) {
            List<Integer> multiples = new ArrayList<>();
            // Scan the whole array for the values divisible by d.
            for (int x : nums) {
                if (x % d == 0) multiples.add(x);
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
