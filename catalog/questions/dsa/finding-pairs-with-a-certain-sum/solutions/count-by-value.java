class FindSumPairs {
    private final HashMap<Integer, Integer> count1 = new HashMap<>();  // how many positions of nums1 hold each value
    private final int[] nums2;
    private final HashMap<Integer, Integer> count2 = new HashMap<>();  // how many positions of nums2 hold each value

    public FindSumPairs(int[] nums1, int[] nums2) {
        this.nums2 = nums2.clone();
        for (int x : nums1) count1.merge(x, 1, Integer::sum);
        for (int x : nums2) count2.merge(x, 1, Integer::sum);
    }

    public void add(int index, int val) {
        int old = nums2[index];
        count2.merge(old, -1, Integer::sum);
        nums2[index] = old + val;
        count2.merge(old + val, 1, Integer::sum);
    }

    public int count(int tot) {
        long total = 0;
        for (Map.Entry<Integer, Integer> entry : count1.entrySet()) {
            total += (long) entry.getValue() * count2.getOrDefault(tot - entry.getKey(), 0);
        }
        return (int) total;
    }
}
