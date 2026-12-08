class Solution {
    public int minLifts(int[] notes, int k) {
        int groups = 1;
        int low = notes[0], high = notes[0];
        for (int i = 1; i < notes.length; i++) {
            low = Math.min(low, notes[i]);
            high = Math.max(high, notes[i]);
            if (high - low > k) {
                groups++;
                low = high = notes[i];
            }
        }
        return groups - 1;
    }
}
