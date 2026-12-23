class Solution {
    public int[] rearrangeArray(int[] nums) {
        int[] result = nums.clone();
        for (int slot = 0; slot < result.length; slot++) {
            boolean wantPositive = slot % 2 == 0;
            // Find the first value at or after this slot with the wanted sign, and move it into the slot.
            int j = slot;
            while ((result[j] > 0) != wantPositive) j++;
            int value = result[j];
            // The values in between shift one place right.
            for (int i = j; i > slot; i--) result[i] = result[i - 1];
            result[slot] = value;
        }
        return result;
    }
}
