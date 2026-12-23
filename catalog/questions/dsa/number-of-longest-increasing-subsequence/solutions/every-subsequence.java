import java.util.*;

class Solution {
    public int countLongestIncreasing(int[] nums) {
        int n = nums.length;
        int best = 0, count = 0;
        // Whether each number is picked, counted up like a binary number. No machine word has enough bits for a long list.
        boolean[] mask = new boolean[n];
        while (true) {
            int bit = 0;
            while (bit < n && mask[bit]) mask[bit++] = false;
            if (bit == n) break;  // every choice has been tried
            mask[bit] = true;
            List<Integer> picked = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (mask[i]) picked.add(nums[i]);
            }
            boolean rising = true;
            for (int i = 0; i + 1 < picked.size(); i++) {
                if (picked.get(i) >= picked.get(i + 1)) rising = false;
            }
            if (!rising) continue;
            if (picked.size() > best) {
                best = picked.size();
                count = 1;
            } else if (picked.size() == best) {
                count++;
            }
        }
        return count;
    }
}
