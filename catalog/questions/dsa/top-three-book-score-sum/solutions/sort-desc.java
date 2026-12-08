class Solution {
    public long topThreeSum(String[] names, int[] scores) {
        int[] ordered = scores.clone();
        Arrays.sort(ordered);
        long total = 0;
        for (int i = ordered.length - 1; i >= 0 && i >= ordered.length - 3; i--) {
            total += ordered[i];
        }
        return total;
    }
}
