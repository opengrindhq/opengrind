class Solution {
    public int[] resultArray(int[] nums) {
        List<Integer> result = new ArrayList<>();
        result.add(nums[0]);
        result.add(nums[1]);
        int split = 1; // first is the places before split, second is the rest
        for (int i = 2; i < nums.length; i++) {
            int endFirst = result.get(split - 1);
            int endSecond = result.get(result.size() - 1);
            if (endFirst > endSecond) {
                result.add(split, nums[i]); // all of second slides one place right
                split++;
            } else {
                result.add(nums[i]);
            }
        }
        int[] answer = new int[nums.length];
        for (int k = 0; k < answer.length; k++) {
            answer[k] = result.get(k);
        }
        return answer;
    }
}
