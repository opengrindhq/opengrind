import java.util.ArrayList;
import java.util.List;

class Solution {
    public int numberOfWays(String corridor) {
        final long MOD = 1_000_000_007L;
        int n = corridor.length();
        long count = 0;
        // Try every set of dividers: mask[i-1] means a divider between positions i-1 and i.
        // mask counts up in binary, lowest bit first; its last slot turns true when every set is tried.
        boolean[] mask = new boolean[n];
        while (!mask[n - 1]) {
            List<String> sections = new ArrayList<>();
            int start = 0;
            for (int i = 1; i <= n; i++) {
                if (i == n || mask[i - 1]) {
                    sections.add(corridor.substring(start, i));
                    start = i;
                }
            }
            List<Long> seats = new ArrayList<>();
            for (String section : sections) seats.add(section.chars().filter(c -> c == 'S').count());
            if (seats.stream().allMatch(held -> held == 2)) count++;
            int bit = 0;
            while (mask[bit]) mask[bit++] = false;
            mask[bit] = true;
        }
        return (int) (count % MOD);
    }
}
