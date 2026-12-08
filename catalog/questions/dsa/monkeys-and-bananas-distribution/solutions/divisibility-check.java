class Solution {
    public boolean canSplit(int k, int n) {
        if (n < 2) return false;
        if (k % n != 0) return false;
        return k / n >= 2;
    }
}
