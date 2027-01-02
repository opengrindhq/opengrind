class Solution {
    public int maxEqualLength(int[] a, int[] b) {
        long sumA = 0, sumB = 0;
        for (int x : a) sumA += x;
        for (int y : b) sumB += y;
        if (sumA != sumB) return -1;
        long[] cutsA = new long[a.length];
        long total = 0;
        for (int i = 0; i < a.length; i++) {
            total += a[i];
            cutsA[i] = total;
        }
        long[] cutsB = new long[b.length];
        total = 0;
        for (int j = 0; j < b.length; j++) {
            total += b[j];
            cutsB[j] = total;
        }
        int count = 0;
        for (long cut : cutsB) {
            for (int i = 0; i < cutsA.length; i++) {
                if (cutsA[i] == cut) {
                    count++;
                    break;
                }
            }
        }
        return count;
    }
}
