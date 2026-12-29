class Solution {
    public int maxIncreasingGroups(int[] usageLimits) {
        int[] limits = usageLimits.clone();
        Arrays.sort(limits);
        long total = 0;  // uses seen so far
        long groups = 0;
        for (int limit : limits) {
            total += limit;
            long needed = (groups + 1) * (groups + 2) / 2;  // uses in groups of 1, 2, ..., groups + 1
            if (total >= needed) groups++;  // one number never adds more than one group
        }
        return (int) groups;
    }
}
