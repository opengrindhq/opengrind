class Solution {
    public int maximizeGreatness(int[] nums) {
        int[] a = nums.clone();
        Arrays.sort(a);
        int waiting = 0, wins = 0;
        for (int value : a) {
            int target = a[waiting];
            if (value > target) {
                waiting++;
                wins++;
            }
        }
        return wins;
    }
}
