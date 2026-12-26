class Solution {
    public boolean canMakeArithmeticProgression(int[] arr) {
        int[] ordered = arr.clone();
        Arrays.sort(ordered);
        int gap = ordered[1] - ordered[0];
        for (int i = 0; i + 1 < ordered.length; i++) {
            if (ordered[i + 1] - ordered[i] != gap) return false;
        }
        return true;
    }
}
