class Solution {
    public int smallestUnreachableOr(int[] nums) {
        for (int target = 1; ; target++) {
            List<Integer> fits = new ArrayList<>();
            for (int v : nums) {
                if ((v | target) == target) fits.add(v);
            }
            int made = 0;
            for (int v : fits) made |= v;
            if (made != target) return target;
        }
    }
}
