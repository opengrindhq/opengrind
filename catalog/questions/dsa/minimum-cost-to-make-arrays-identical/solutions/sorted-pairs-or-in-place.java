class Solution {
    public long minCost(int[] arr, int[] brr, long k) {
        // Fixing every position where it stands.
        long inPlace = 0;
        for (int i = 0; i < arr.length; i++) inPlace += Math.abs((long) arr[i] - brr[i]);
        // One rearrangement, cut into single elements, followed by fixing the gaps between sorted pairs.
        int[] sortedArr = arr.clone(), sortedBrr = brr.clone();
        Arrays.sort(sortedArr);
        Arrays.sort(sortedBrr);
        long rearranged = k;
        for (int i = 0; i < arr.length; i++) rearranged += Math.abs((long) sortedArr[i] - sortedBrr[i]);
        return Math.min(inPlace, rearranged);
    }
}
