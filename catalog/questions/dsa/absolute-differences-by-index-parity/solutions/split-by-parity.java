class Solution {
    public int[] indexParityGaps(int[] arr) {
        int[] running = new int[2];
        boolean[] seen = new boolean[2];
        for (int i = 0; i < arr.length; i++) {
            int p = i % 2;
            if (!seen[p]) {
                running[p] = arr[i];
                seen[p] = true;
            } else {
                running[p] = Math.abs(running[p] - arr[i]);
            }
        }
        return running;
    }
}
