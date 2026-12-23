class Solution {
    public int[] nextGreaterElement(int[] nums1, int[] nums2) {
        int[] answer = new int[nums1.length];
        for (int i = 0; i < nums1.length; i++) {
            int value = nums1[i];
            int place = 0;
            while (nums2[place] != value) {
                place++;
            }
            int found = -1;
            for (int j = place + 1; j < nums2.length; j++) {
                if (nums2[j] > value) {
                    found = nums2[j];
                    break;
                }
            }
            answer[i] = found;
        }
        return answer;
    }
}
