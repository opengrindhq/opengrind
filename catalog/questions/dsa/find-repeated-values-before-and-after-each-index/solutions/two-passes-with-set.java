class Solution {
    public List<String> repeatFlags(int[] nums) {
        int n = nums.length;
        char[] after = new char[n];
        char[] before = new char[n];
        Arrays.fill(after, '0');
        Arrays.fill(before, '0');
        HashSet<Integer> seen = new HashSet<>();
        for (int i = n - 1; i >= 0; i--) {
            if (seen.contains(nums[i])) after[i] = '1';
            seen.add(nums[i]);
        }
        seen.clear();
        for (int i = 0; i < n; i++) {
            if (seen.contains(nums[i])) before[i] = '1';
            seen.add(nums[i]);
        }
        return Arrays.asList(new String(after), new String(before));
    }
}
