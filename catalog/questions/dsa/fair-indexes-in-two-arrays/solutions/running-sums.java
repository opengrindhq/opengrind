class Solution {
    public int countFairIndexes(int[] a, int[] b) {
        long totalA = 0, totalB = 0;
        for (int x : a) totalA += x;
        for (int x : b) totalB += x;
        if (totalA != totalB || totalA % 2 != 0) return 0;
        long half = totalA / 2;
        long leftA = 0, leftB = 0;
        int count = 0;
        for (int k = 0; k + 1 < a.length; k++) {
            leftA += a[k];
            leftB += b[k];
            if (leftA == half && leftB == half) count++;
        }
        return count;
    }
}
