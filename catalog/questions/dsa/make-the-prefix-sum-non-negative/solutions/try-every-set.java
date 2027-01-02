class Solution {
    // moved holds indices in rising order. Is every running total 0 or more once they are at the end?
    private boolean works(int[] nums, List<Integer> moved) {
        List<Integer> kept = new ArrayList<>();
        List<Integer> sent = new ArrayList<>();
        int m = 0;
        for (int i = 0; i < nums.length; i++) {
            if (m < moved.size() && moved.get(m) == i) {
                sent.add(nums[i]);
                m++;
            } else {
                kept.add(nums[i]);
            }
        }
        List<Long> totals = new ArrayList<>();
        long total = 0;
        for (int x : kept) {
            total += x;
            totals.add(total);
        }
        for (int x : sent) {
            total += x;
            totals.add(total);
        }
        return Collections.min(totals) >= 0;
    }

    // Does any set work that adds `left` more numbers to moved, all from negatives.get(from) on?
    private boolean anyWorks(int left, int from, List<Integer> moved, int[] nums, List<Integer> negatives) {
        if (left == 0) return works(nums, moved);
        for (int k = from; k + left <= negatives.size(); k++) {
            moved.add(negatives.get(k));
            boolean found = anyWorks(left - 1, k + 1, moved, nums, negatives);
            moved.remove(moved.size() - 1);
            if (found) return true;
        }
        return false;
    }

    public int minOperations(int[] nums) {
        // Try every set of negative numbers to move, smallest sets first. moved holds their indices.
        List<Integer> negatives = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] < 0) negatives.add(i);
        }
        for (int size = 0; size <= negatives.size(); size++) {
            if (anyWorks(size, 0, new ArrayList<>(), nums, negatives)) return size;
        }
        return negatives.size();
    }
}
