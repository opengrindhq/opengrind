class Solution {
    public int[] mostCompetitive(int[] nums, int k) {
        int[] picks = new int[k];
        int size = 0; // how many picks we hold
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            int rest = n - i; // values still to read, this one included
            while (size > 0 && picks[size - 1] > value) {
                int below = size - 1;
                int longest = below + rest; // the longest list we could still build without the top pick
                if (longest < k) {
                    break;
                }
                size--;
            }
            if (size < k) {
                picks[size++] = value;
            }
        }
        return picks;
    }
}
