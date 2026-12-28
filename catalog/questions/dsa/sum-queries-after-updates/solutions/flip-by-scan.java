class Solution {
    public long[] handleQuery(int[] nums1, int[] nums2, int[][] queries) {
        int[] bits = nums1.clone();
        int ones = 0;
        for (int bit : bits) ones += bit;
        long total = 0;
        for (int x : nums2) total += x;
        List<Long> answers = new ArrayList<>();
        for (int[] q : queries) {
            if (q[0] == 1) {
                for (int i = q[1]; i <= q[2]; i++) {
                    if (bits[i] == 1) {
                        ones--;
                    } else {
                        ones++;
                    }
                    bits[i] ^= 1;
                }
            } else if (q[0] == 2) {
                long growth = (long) q[1] * ones;
                total += growth;
            } else {
                answers.add(total);
            }
        }
        long[] result = new long[answers.size()];
        for (int i = 0; i < result.length; i++) result[i] = answers.get(i);
        return result;
    }
}
