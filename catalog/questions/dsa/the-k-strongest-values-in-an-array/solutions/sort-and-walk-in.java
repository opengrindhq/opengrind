class Solution {
    public int[] getStrongest(int[] arr, int k) {
        int[] ordered = arr.clone();
        Arrays.sort(ordered);
        int middle = (ordered.length - 1) / 2;
        int centre = ordered[middle];
        int left = 0, right = ordered.length - 1;
        int[] picked = new int[k];
        for (int i = 0; i < k; i++) {
            int low = ordered[left], high = ordered[right];
            int lowGap = Math.abs(low - centre);
            int highGap = Math.abs(high - centre);
            // On a distance tie the right end holds the bigger value, so it is the stronger one.
            if (highGap >= lowGap) {
                picked[i] = high;
                right--;
            } else {
                picked[i] = low;
                left++;
            }
        }
        return picked;
    }
}
