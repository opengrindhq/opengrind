class Solution {
    public int[] sampleIndices(int low, int high) {
        Random rnd = new Random();
        int k = low + rnd.nextInt(high - low + 1);
        boolean[] taken = new boolean[12];
        int[] picked = new int[k];
        int size = 0;
        while (size < k) {
            int index = rnd.nextInt(12);
            if (!taken[index]) {
                taken[index] = true;
                picked[size] = index;
                size++;
            }
        }
        return picked;
    }
}
