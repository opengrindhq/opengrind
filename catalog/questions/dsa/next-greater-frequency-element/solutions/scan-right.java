class Solution {
    public int[] nextGreaterFrequency(int[] nums) {
        Map<Integer, Integer> freq = new HashMap<>();
        for (int x : nums) freq.merge(x, 1, Integer::sum);
        int n = nums.length;
        int[] counts = new int[n]; // how often the value at each position appears
        for (int i = 0; i < n; i++) counts[i] = freq.get(nums[i]);
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            int answer = -1;
            for (int j = i + 1; j < n; j++) {
                if (counts[j] > counts[i]) {
                    answer = nums[j];
                    break;
                }
            }
            result[i] = answer;
        }
        return result;
    }
}
