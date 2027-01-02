class Solution {
    public int[] langford(int n) {
        if (n % 4 != 0 && n % 4 != 3) return new int[]{-1};
        int[] slots = new int[2 * n];
        if (place(slots, n)) return slots;
        return new int[]{-1};
    }

    private boolean place(int[] slots, int k) {
        if (k == 0) return true;
        for (int start = 0; start < slots.length - k - 1; start++) {
            int second = start + k + 1;
            if (slots[start] == 0 && slots[second] == 0) {
                slots[start] = slots[second] = k;
                if (place(slots, k - 1)) return true;
                slots[start] = slots[second] = 0;
            }
        }
        return false;
    }
}
