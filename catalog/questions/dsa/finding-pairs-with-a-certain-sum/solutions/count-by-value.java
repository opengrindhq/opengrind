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
        int changed = old + val;
        nums2[index] = changed;
        count2.merge(old, -1, Integer::sum);
        count2.merge(changed, 1, Integer::sum);
    }

    public int count(int tot) {
        long total = 0;
        for (Map.Entry<Integer, Integer> entry : count1.entrySet()) {
            int x = entry.getKey(), times = entry.getValue();
            int need = tot - x;  // the only value that pairs with x
            int partners = count2.getOrDefault(need, 0);
            long pairs = (long) times * partners;
            total += pairs;
        }
        return (int) total;
    }
}
