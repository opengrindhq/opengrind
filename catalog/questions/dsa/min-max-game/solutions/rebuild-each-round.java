class Solution {
    public int minMaxGame(int[] nums) {
        int[] kept = nums;
        while (kept.length > 1) {
            int[] current = kept;
            int pairs = current.length / 2;
            kept = new int[pairs];
            for (int i = 0; i < pairs; i++) {
                int left = current[2 * i], right = current[2 * i + 1];
                int parity = i % 2;
                kept[i] = parity == 0 ? Math.min(left, right) : Math.max(left, right);
            }
        }
        return kept[0];
    }
}
