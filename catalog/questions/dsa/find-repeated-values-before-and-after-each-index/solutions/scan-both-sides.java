class Solution {
    public List<String> repeatFlags(int[] nums) {
        int n = nums.length;
        char[] after = new char[n];
        char[] before = new char[n];
        Arrays.fill(after, '0');
        Arrays.fill(before, '0');
        for (int i = 0; i < n; i++) {
            int right = i + 1;
            while (right < n && nums[right] != nums[i]) right++;
            if (right < n) after[i] = '1';
            int left = i - 1;
            while (left >= 0 && nums[left] != nums[i]) left--;
            if (left >= 0) before[i] = '1';
        }
        return Arrays.asList(new String(after), new String(before));
    }
}
