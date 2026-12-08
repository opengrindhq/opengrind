class Solution {
    public int countHillValley(int[] nums) {
        List<Integer> runs = new ArrayList<>();
        for (int value : nums) {
            if (runs.isEmpty() || runs.get(runs.size() - 1) != value) {
                runs.add(value);
            }
        }
        int count = 0;
        for (int i = 1; i + 1 < runs.size(); i++) {
            int left = runs.get(i - 1), middle = runs.get(i), right = runs.get(i + 1);
            if ((middle > left && middle > right) || (middle < left && middle < right)) {
                count++;
            }
        }
        return count;
    }
}
