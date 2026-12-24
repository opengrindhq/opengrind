class Solution {
    public List<Integer> removeDuplicates(int[] nums) {
        List<Integer> kept = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            int copies = 0;
            for (int j = 0; j < i; j++) {
                if (nums[j] == x) {
                    copies++;
                }
            }
            if (copies < 2) {
                kept.add(x);
            }
        }
        return kept;
    }
}
