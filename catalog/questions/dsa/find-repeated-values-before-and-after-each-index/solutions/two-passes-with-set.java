class Solution {
    public List<String> repeatFlags(int[] nums) {
        int n = nums.length;
        char[] after = new char[n];
        char[] before = new char[n];
        Arrays.fill(after, '0');
        Arrays.fill(before, '0');
        HashSet<Integer> later = new HashSet<>();
        for (int i = n - 1; i >= 0; i--) {
            if (later.contains(nums[i])) after[i] = '1';
            later.add(nums[i]);
        }
        HashSet<Integer> earlier = new HashSet<>();
        for (int j = 0; j < n; j++) {
            if (earlier.contains(nums[j])) before[j] = '1';
            earlier.add(nums[j]);
        }
        return Arrays.asList(new String(after), new String(before));
    }
}
