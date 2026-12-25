import java.util.*;

class Solution {
    public String findDifferentBinaryString(String[] nums) {
        int n = nums.length;
        Set<String> taken = new HashSet<>(Arrays.asList(nums));
        // Only n strings are taken, so one of these n + 1 candidates is free.
        for (int value = 0; value <= n; value++) {
            StringBuilder bits = new StringBuilder();
            for (int place = n - 1; place >= 0; place--) {
                bits.append((value >> place) & 1);
            }
            String candidate = bits.toString();
            if (!taken.contains(candidate)) return candidate;
        }
        return "";  // never reached
    }
}
