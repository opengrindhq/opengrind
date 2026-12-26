class Solution {
    public int[][] mergeArrays(int[][] nums1, int[][] nums2) {
        List<int[]> result = new ArrayList<>();
        for (int[] pair1 : nums1) {
            int id1 = pair1[0], val1 = pair1[1];
            int total = val1;
            for (int[] pair2 : nums2) {
                int id2 = pair2[0], val2 = pair2[1];
                if (id2 == id1) total += val2;
            }
            result.add(new int[] {id1, total});
        }
        for (int[] pair2 : nums2) {
            int id2 = pair2[0], val2 = pair2[1];
            boolean missing = true;
            for (int[] pair1 : nums1) {
                if (pair1[0] == id2) {
                    missing = false;
                    break;
                }
            }
            if (missing) result.add(new int[] {id2, val2});
        }
        result.sort((a, b) -> Integer.compare(a[0], b[0]));
        return result.toArray(new int[0][]);
    }
}
