class Solution {
    private final int[] original;
    private final Random rng = new Random();

    public Solution(int[] nums) {
        original = nums.clone();
    }

    public int[] reset() {
        return original.clone();
    }

    public int[] shuffle() {
        List<Integer> pool = new ArrayList<>();
        for (int v : original) {
            pool.add(v);
        }
        int[] result = new int[original.length];
        int size = 0;
        while (!pool.isEmpty()) {
            int pick = rng.nextInt(pool.size());
            int value = pool.remove(pick);
            result[size++] = value;
        }
        return result;
    }
}
