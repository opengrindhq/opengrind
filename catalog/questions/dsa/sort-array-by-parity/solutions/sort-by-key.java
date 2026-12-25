import java.util.Arrays;
import java.util.Comparator;

class Solution {
    private record Keyed(int key, int num) {}

    public int[] sortArrayByParity(int[] nums) {
        Keyed[] keyed = new Keyed[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int key = nums[i] % 2;  // 0 for even, 1 for odd
            keyed[i] = new Keyed(key, nums[i]);
        }
        Keyed[] byKey = keyed.clone();
        Arrays.sort(byKey, Comparator.comparingInt(Keyed::key));
        int[] result = new int[nums.length];
        for (int i = 0; i < nums.length; i++) result[i] = byKey[i].num();
        return result;
    }
}
