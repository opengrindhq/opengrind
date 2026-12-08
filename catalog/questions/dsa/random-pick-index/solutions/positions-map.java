class Solution {
    private final HashMap<Integer, List<Integer>> positions = new HashMap<>();
    private final Random random = new Random();

    public Solution(int[] nums) {
        for (int i = 0; i < nums.length; i++) {
            positions.computeIfAbsent(nums[i], key -> new ArrayList<>()).add(i);
        }
    }

    public int pick(int target) {
        List<Integer> list = positions.get(target);
        return list.get(random.nextInt(list.size()));
    }
}
