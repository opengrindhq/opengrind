class Solution {
    public long maximumTotalSum(int[] maximumHeight) {
        int[] caps = maximumHeight.clone();
        Arrays.sort(caps);
        long total = 0;
        long ceiling = Long.MAX_VALUE;
        for (int i = caps.length - 1; i >= 0; i--) {
            long height = Math.min(caps[i], ceiling - 1);
            if (height < 1) return -1;
            total += height;
            ceiling = height;
        }
        return total;
    }
}
