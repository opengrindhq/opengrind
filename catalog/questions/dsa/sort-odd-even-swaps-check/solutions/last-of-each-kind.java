class Solution {
    public int canSortByParitySwaps(int[] arr) {
        int[] last = {-1, -1}; // the last even value and the last odd value read; -1 is none yet
        for (int x : arr) {
            int parity = x % 2;
            int before = last[parity];
            if (x < before) return 0;
            last[parity] = x;
        }
        return 1;
    }
}
