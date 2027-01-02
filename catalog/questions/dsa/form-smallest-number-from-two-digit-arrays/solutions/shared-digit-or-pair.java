class Solution {
    public int minNumber(int[] nums1, int[] nums2) {
        boolean[] inFirst = new boolean[10];
        boolean[] inSecond = new boolean[10];
        for (int d : nums1) inFirst[d] = true;
        for (int d : nums2) inSecond[d] = true;
        for (int digit = 1; digit <= 9; digit++) {
            if (inFirst[digit] && inSecond[digit]) return digit; // one digit beats any two-digit number
        }
        int smallest1 = Arrays.stream(nums1).min().getAsInt();
        int smallest2 = Arrays.stream(nums2).min().getAsInt();
        int tens = Math.min(smallest1, smallest2);
        int ones = Math.max(smallest1, smallest2);
        return tens * 10 + ones;
    }
}
