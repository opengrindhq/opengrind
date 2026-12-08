class Solution {
    public String largestNumber(int[] nums) {
        String[] parts = new String[nums.length];
        for (int i = 0; i < nums.length; i++) parts[i] = String.valueOf(nums[i]);
        Arrays.sort(parts, (a, b) -> (b + a).compareTo(a + b));
        StringBuilder joined = new StringBuilder();
        for (String p : parts) joined.append(p);
        return joined.charAt(0) == '0' ? "0" : joined.toString();
    }
}
