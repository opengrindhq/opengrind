class Solution {
    public int miceAndCheese(int[] reward1, int[] reward2, int k) {
        // Let the second mouse eat everything, and note what each cheese would gain by switching.
        int allSecond = 0;
        Integer[] gains = new Integer[reward1.length];
        for (int i = 0; i < reward1.length; i++) {
            int a = reward1[i], b = reward2[i];
            allSecond += b;
            int gain = a - b;
            gains[i] = gain;
        }
        // Then switch the k cheeses with the biggest gains.
        Integer[] biggest = gains.clone();
        Arrays.sort(biggest, Collections.reverseOrder());
        int total = allSecond;
        for (int j = 0; j < k; j++) {
            int taken = biggest[j];
            total += taken;
        }
        return total;
    }
}
