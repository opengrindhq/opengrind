class Solution {
    public int firstUnique(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) counts.merge(x, 1, Integer::sum);
        for (int x : nums) {
            if (counts.get(x) == 1) return x;
        }
        return -1;
    }
}
