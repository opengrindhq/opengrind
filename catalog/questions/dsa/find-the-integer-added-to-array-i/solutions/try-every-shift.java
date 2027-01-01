class Solution {
    public int addedInteger(int[] nums1, int[] nums2) {
        int[] target = nums2.clone();
        Arrays.sort(target);
        for (int value : nums2) {
            int x = value - nums1[0]; // the shift that turns nums1[0] into this value
            int[] shifted = new int[nums1.length];
            for (int i = 0; i < nums1.length; i++) shifted[i] = nums1[i] + x;
            Arrays.sort(shifted);
            if (Arrays.equals(shifted, target)) return x;
        }
        return 0; // never reached: the input always has an answer
    }
}
