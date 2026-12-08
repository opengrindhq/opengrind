class Solution {
    public int maxIncreasingGroups(int[] usageLimits) {
        int[] limits = usageLimits.clone();
        Arrays.sort(limits);
        long total = 0;
        long groups = 0;
        for (int limit : limits) {
            total += limit;
            if (total >= (groups + 1) * (groups + 2) / 2) groups++;
        }
        return (int) groups;
    }
}
