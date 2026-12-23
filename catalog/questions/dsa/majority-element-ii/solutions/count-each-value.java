class Solution {
    public List<Integer> majorityElement(int[] nums) {
        int n = nums.length;
        Set<Integer> distinct = new HashSet<>();
        for (int value : nums) distinct.add(value);
        List<Integer> result = new ArrayList<>();
        for (int value : distinct) {
            int count = 0; // reads the whole list
            for (int other : nums) {
                if (other == value) count++;
            }
            int tripled = 3 * count;
            if (tripled > n) result.add(value);
        }
        return result;
    }
}
