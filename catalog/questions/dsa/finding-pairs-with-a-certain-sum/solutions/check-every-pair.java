class FindSumPairs {
    private final int[] nums1;
    private final int[] nums2;

    public FindSumPairs(int[] nums1, int[] nums2) {
        this.nums1 = nums1.clone();
        this.nums2 = nums2.clone();
    }

    public void add(int index, int val) {
        nums2[index] += val;
    }

    public int count(int tot) {
        int total = 0;
        for (int a : nums1) {
            int[] sums = new int[nums2.length];  // this value with every position of nums2
            for (int j = 0; j < nums2.length; j++) sums[j] = a + nums2[j];
            int found = 0;
            for (int sum : sums) {
                if (sum == tot) found++;
            }
            total += found;
        }
        return total;
    }
}
