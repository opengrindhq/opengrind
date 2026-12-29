class Solution {
    public int countUniqueXorTriplets(int[] nums) {
        int n = nums.length;
        boolean[] results = new boolean[2048];  // values up to 1500 fit in 11 bits, so every XOR is below 2048
        for (int i = 0; i < n; i++)
            for (int j = i; j < n; j++) {  // j starts at i, so positions may repeat
                int pair = nums[i] ^ nums[j];
                for (int k = j; k < n; k++) {
                    int value = pair ^ nums[k];
                    results[value] = true;
                }
            }
        int count = 0;
        for (boolean r : results)
            if (r) count++;
        return count;
    }
}
