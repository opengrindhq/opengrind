class Solution {
    public int[] extremeMedians(int[] nums, int k) {
        int[] s = nums.clone();
        Arrays.sort(s);
        int n = s.length;
        int below = (k - 1) / 2;  // how many chosen values come before the median
        int above = k - 1 - below;  // how many come after it
        List<Integer> possible = new ArrayList<>();  // the values that can be a median, smallest first
        for (int p = 0; p < n; p++) {
            int before = p;
            int after = n - 1 - p;
            if (before >= below && after >= above) possible.add(s[p]);
        }
        return new int[]{possible.get(possible.size() - 1), possible.get(0)};
    }
}
