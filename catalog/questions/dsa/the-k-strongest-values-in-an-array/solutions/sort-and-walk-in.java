class Solution {
    public int[] getStrongest(int[] arr, int k) {
        int[] ordered = arr.clone();
        Arrays.sort(ordered);
        int centre = ordered[(ordered.length - 1) / 2];
        int left = 0, right = ordered.length - 1;
        int[] picked = new int[k];
        for (int i = 0; i < k; i++) {
            // On a distance tie the right end holds the bigger value, so it is the stronger one.
            if (Math.abs(ordered[right] - centre) >= Math.abs(ordered[left] - centre)) {
                picked[i] = ordered[right--];
            } else {
                picked[i] = ordered[left++];
            }
        }
        return picked;
    }
}
