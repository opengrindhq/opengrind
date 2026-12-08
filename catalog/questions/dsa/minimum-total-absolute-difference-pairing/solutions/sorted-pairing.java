class Solution {
    public long minAbsorbedEnergy(int[] first, int[] second) {
        int[] a = first.clone();
        int[] b = second.clone();
        Arrays.sort(a);
        Arrays.sort(b);
        long total = 0;
        for (int i = 0; i < a.length; i++) {
            total += Math.abs((long) a[i] - b[i]);
        }
        return total;
    }
}
