import java.util.Arrays;

class Solution {
    public int maximumLength(int[] nums) {
        int n = nums.length;
        int[] parity = new int[n];
        for (int i = 0; i < n; i++) {
            parity[i] = nums[i] % 2;
        }
        // The longest good list ending at nums[i], with every pair sum even and with every pair sum odd.
        // A number alone is a list of 1.
        int[] even = new int[n];
        int[] odd = new int[n];
        Arrays.fill(even, 1);
        Arrays.fill(odd, 1);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                if (parity[j] == parity[i]) {
                    even[i] = Math.max(even[i], even[j] + 1);
                } else {
                    odd[i] = Math.max(odd[i], odd[j] + 1);
                }
            }
        }
        return Math.max(Arrays.stream(even).max().getAsInt(), Arrays.stream(odd).max().getAsInt());
    }
}
