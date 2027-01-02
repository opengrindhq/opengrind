class Solution {
    private List<Integer> picked;  // positions in nums of the chosen numbers
    private int largest;
    private int smallest;

    public int[] extremeMedians(int[] nums, int k) {
        int slot = (k - 1) / 2;  // where the median sits in a sorted group, counting from 0
        picked = new ArrayList<>();
        largest = -1000000000;
        smallest = 1000000000;
        choose(nums, k, slot, 0);
        return new int[]{largest, smallest};
    }

    private void measure(int[] nums, int slot) {
        int[] group = new int[picked.size()];
        for (int j = 0; j < group.length; j++) group[j] = nums[picked.get(j)];
        Arrays.sort(group);
        int median = group[slot];
        largest = Math.max(largest, median);
        smallest = Math.min(smallest, median);
    }

    private void choose(int[] nums, int k, int slot, int start) {
        if (picked.size() == k) {
            measure(nums, slot);
            return;
        }
        int n = nums.length;
        int need = k - picked.size();
        for (int i = start; i <= n - need; i++) {  // leave enough numbers to finish the group
            picked.add(i);
            choose(nums, k, slot, i + 1);
            picked.remove(picked.size() - 1);
        }
    }
}
