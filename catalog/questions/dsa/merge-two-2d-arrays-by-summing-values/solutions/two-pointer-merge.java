class Solution {
    public int[][] mergeArrays(int[][] nums1, int[][] nums2) {
        int[][] result = new int[nums1.length + nums2.length][];
        int count = 0;
        int i = 0, j = 0;
        while (i < nums1.length && j < nums2.length) {
            int id1 = nums1[i][0], val1 = nums1[i][1];
            int id2 = nums2[j][0], val2 = nums2[j][1];
            if (id1 == id2) {
                result[count++] = new int[] {id1, val1 + val2};
                i++;
                j++;
            } else if (id1 < id2) {
                result[count++] = new int[] {id1, val1};
                i++;
            } else {
                result[count++] = new int[] {id2, val2};
                j++;
            }
        }
        for (; i < nums1.length; i++) result[count++] = new int[] {nums1[i][0], nums1[i][1]};
        for (; j < nums2.length; j++) result[count++] = new int[] {nums2[j][0], nums2[j][1]};
        return Arrays.copyOf(result, count);
    }
}
