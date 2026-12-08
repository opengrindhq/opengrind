class Solution {
    public boolean canArrange(int[] arr, int k) {
        int[] count = new int[k];
        for (int x : arr) {
            count[((x % k) + k) % k]++;
        }
        for (int r = 0; r < k; r++) {
            int partner = (k - r) % k;
            if (partner == r) {
                // This group can only pair with itself, so it must split evenly.
                if (count[r] % 2 != 0) return false;
            } else if (count[r] != count[partner]) {
                return false;
            }
        }
        return true;
    }
}
