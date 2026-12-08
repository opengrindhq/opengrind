class Solution {
    public String kthLargestNumber(String[] nums, int k) {
        String[] ordered = nums.clone();
        Arrays.sort(ordered, (a, b) -> {
            if (a.length() != b.length()) {
                return b.length() - a.length();
            }
            return b.compareTo(a);
        });
        return ordered[k - 1];
    }
}
