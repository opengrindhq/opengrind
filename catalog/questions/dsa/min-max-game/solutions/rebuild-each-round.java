class Solution {
    public int minMaxGame(int[] nums) {
        int[] current = nums;
        while (current.length > 1) {
            int[] next = new int[current.length / 2];
            for (int i = 0; i < next.length; i++) {
                int a = current[2 * i], b = current[2 * i + 1];
                next[i] = i % 2 == 0 ? Math.min(a, b) : Math.max(a, b);
            }
            current = next;
        }
        return current[0];
    }
}
