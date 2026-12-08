class Solution {
    public boolean hasPythagoreanTriplet(int[] nums) {
        int n = nums.length;
        int[] sq = new int[n];
        for (int i = 0; i < n; i++) sq[i] = nums[i] * nums[i];
        Arrays.sort(sq);
        for (int k = n - 1; k >= 2; k--) {
            int i = 0, j = k - 1;
            while (i < j) {
                int s = sq[i] + sq[j];
                if (s == sq[k]) return true;
                if (s < sq[k]) i++;
                else j--;
            }
        }
        return false;
    }
}
