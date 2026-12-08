class Solution {
    public double trimMean(int[] arr) {
        int[] ordered = arr.clone();
        Arrays.sort(ordered);
        int n = ordered.length;
        int cut = n / 20;
        long sum = 0;
        for (int i = cut; i < n - cut; i++) {
            sum += ordered[i];
        }
        return (double) sum / (n - 2 * cut);
    }
}
