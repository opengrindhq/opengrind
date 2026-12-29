class Solution {
    public long minCost(int[] arr, int[] brr, long k) {
        // Plan one: keep the order and fix every position where it stands.
        long inPlace = 0;
        for (int i = 0; i < arr.length; i++) {
            long gap = Math.abs((long) arr[i] - brr[i]);
            inPlace += gap;
        }
        // Plan two: pay k once, cut arr into single elements, and fix the gaps between sorted pairs.
        int[] sortedArr = arr.clone(), sortedBrr = brr.clone();
        Arrays.sort(sortedArr);
        Arrays.sort(sortedBrr);
        long rearranged = k;
        for (int i = 0; i < arr.length; i++) {
            long pairGap = Math.abs((long) sortedArr[i] - sortedBrr[i]);
            rearranged += pairGap;
        }
        return Math.min(inPlace, rearranged);
    }
}
