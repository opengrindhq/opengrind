class Solution {
    public int findSmallestInteger(int[] nums, int value) {
        int[] count = new int[value];
        for (int x : nums) {
            count[((x % value) + value) % value]++;
        }
        int k = 0;
        while (count[k % value] > 0) {
            count[k % value]--;
            k++;
        }
        return k;
    }
}
