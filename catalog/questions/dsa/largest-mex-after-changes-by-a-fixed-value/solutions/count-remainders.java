class Solution {
    public int findSmallestInteger(int[] nums, int value) {
        int[] count = new int[value];
        for (int x : nums) {
            int group = ((x % value) + value) % value;
            count[group]++;
        }
        int k = 0;
        int needed = 0;
        while (count[needed] > 0) {
            count[needed]--;
            k++;
            needed = k % value;
        }
        return k;
    }
}
