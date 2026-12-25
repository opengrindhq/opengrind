class Solution {
    public boolean canMakeArithmeticProgression(int[] arr) {
        int[] ordered = arr.clone();
        Arrays.sort(ordered);
        int gap = ordered[1] - ordered[0];
        for (int i = 0; i + 1 < ordered.length; i++) {
            int left = ordered[i];
            int right = ordered[i + 1];
            int nextGap = right - left;
            if (nextGap != gap) return false;
        }
        return true;
    }
}
