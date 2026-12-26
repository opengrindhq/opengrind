class Solution {
    public int minPatches(int[] nums, int n) {
        // `sums` holds every total from 0 to n that some of the numbers make.
        Set<Long> sums = new HashSet<>();
        sums.add(0L);
        long gap = 1;
        int i = 0, patches = 0;
        while (i < nums.length || gap <= n) {
            long x;
            if (i < nums.length) {
                x = nums[i];
                i++;
            } else {
                x = gap;
                patches++;
            }
            List<Long> added = new ArrayList<>();
            for (long s : sums) {
                if (s + x <= n) added.add(s + x);
            }
            sums.addAll(added);
            while (sums.contains(gap)) gap++;
        }
        return patches;
    }
}
