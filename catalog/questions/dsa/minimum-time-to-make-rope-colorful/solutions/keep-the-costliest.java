class Solution {
    public int minCost(String colors, int[] neededTime) {
        int n = colors.length();
        int total = 0;
        int i = 0;
        while (i < n) {
            int j = i, sum = 0, best = 0;
            while (j < n && colors.charAt(j) == colors.charAt(i)) {
                sum += neededTime[j];
                best = Math.max(best, neededTime[j]);
                j++;
            }
            total += sum - best;
            i = j;
        }
        return total;
    }
}
