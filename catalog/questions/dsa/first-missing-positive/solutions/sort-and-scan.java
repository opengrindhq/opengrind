import java.util.Arrays;

class Solution {
    public int firstMissingPositive(int[] nums) {
        Arrays.sort(nums);
        int answer = 1;
        for (int x : nums) {
            if (x == answer) {
                answer++;
            } else if (x > answer) {
                break;
            }
        }
        return answer;
    }
}
