class Solution {
    public int[] maxScoreIndices(int[] nums) {
        int n = nums.length;
        int onesRight = 0;  // ones in the right part; every element starts there
        for (int v : nums) onesRight += v;
        int zerosLeft = 0;  // zeros in the left part, which starts empty
        int best = -1;
        List<Integer> splits = new ArrayList<>();
        for (int i = 0; i <= n; i++) {
            int score = zerosLeft + onesRight;
            if (score > best) {
                best = score;
                splits.clear();
                splits.add(i);
            } else if (score == best) {
                splits.add(i);
            }
            if (i < n) {
                if (nums[i] == 0) {
                    zerosLeft++;
                } else {
                    onesRight--;
                }
            }
        }
        int[] out = new int[splits.size()];
        for (int k = 0; k < out.length; k++) out[k] = splits.get(k);
        return out;
    }
}
