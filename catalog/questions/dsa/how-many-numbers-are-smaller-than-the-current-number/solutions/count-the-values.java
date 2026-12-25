class Solution {
    public int[] smallerNumbersThanCurrent(int[] nums) {
        int[] count = new int[101];
        for (int x : nums) {
            count[x]++;
        }
        // smaller[v] is how many numbers in the list are below v, for each v in the list.
        int[] smaller = new int[101];
        int total = 0;
        for (int v = 0; v < 101; v++) {
            if (count[v] > 0) {
                smaller[v] = total;
                total += count[v];
            }
        }
        int[] answer = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            answer[i] = smaller[nums[i]];
        }
        return answer;
    }
}
