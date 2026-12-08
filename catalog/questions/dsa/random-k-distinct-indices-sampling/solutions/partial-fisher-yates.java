class Solution {
    public int[] sampleIndices(int low, int high) {
        Random rnd = new Random();
        int k = low + rnd.nextInt(high - low + 1);
        int[] pool = new int[12];
        for (int i = 0; i < 12; i++) {
            pool[i] = i;
        }
        for (int i = 0; i < k; i++) {
            int j = i + rnd.nextInt(12 - i);
            int tmp = pool[i];
            pool[i] = pool[j];
            pool[j] = tmp;
        }
        return Arrays.copyOf(pool, k);
    }
}
