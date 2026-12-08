class Solution {
    private final int[] original;
    private final int[] current;
    private final Random rng = new Random();

    public Solution(int[] nums) {
        original = nums.clone();
        current = nums.clone();
    }

    public int[] reset() {
        System.arraycopy(original, 0, current, 0, original.length);
        return current.clone();
    }

    public int[] shuffle() {
        for (int i = current.length - 1; i > 0; i--) {
            int j = rng.nextInt(i + 1);
            int t = current[i];
            current[i] = current[j];
            current[j] = t;
        }
        return current.clone();
    }
}
