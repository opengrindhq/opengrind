class Solution {
    public int minIncrementForUnique(int[] nums) {
        Set<Integer> taken = new HashSet<>();
        long moves = 0;
        for (int x : nums) {
            int slot = x;
            while (taken.contains(slot)) {
                slot++;
            }
            taken.add(slot);
            int distance = slot - x;
            moves += distance;
        }
        return (int) moves;
    }
}
