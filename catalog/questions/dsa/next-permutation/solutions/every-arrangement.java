class Solution {
    private void build(int[] front, int[] rest, List<int[]> made) {
        if (rest.length == 0) {
            made.add(front);
            return;
        }
        for (int k = 0; k < rest.length; k++) {
            int[] longer = Arrays.copyOf(front, front.length + 1);
            longer[front.length] = rest[k];
            int[] others = new int[rest.length - 1];
            System.arraycopy(rest, 0, others, 0, k);
            System.arraycopy(rest, k + 1, others, k, others.length - k);
            build(longer, others, made);
        }
    }

    public void nextPermutation(int[] nums) {
        List<int[]> made = new ArrayList<>();
        build(new int[0], nums.clone(), made);
        int[] best = null;
        for (int[] arrangement : made) {
            if (Arrays.compare(arrangement, nums) > 0
                    && (best == null || Arrays.compare(arrangement, best) < 0)) {
                best = arrangement;
            }
        }
        if (best != null) {
            System.arraycopy(best, 0, nums, 0, nums.length);
        } else {
            Arrays.sort(nums);
        }
    }
}
