class Solution {
    private final HashMap<Integer, List<Integer>> positions = new HashMap<>();
    private final Random random = new Random();

    public Solution(int[] nums) {
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            positions.computeIfAbsent(value, key -> new ArrayList<>()).add(i);
        }
    }

    public int pick(int target) {
        List<Integer> matches = positions.get(target);
        int slot = random.nextInt(matches.size());
        return matches.get(slot);
    }
}
