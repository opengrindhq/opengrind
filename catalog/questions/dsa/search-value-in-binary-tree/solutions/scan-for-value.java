class Solution {
    public boolean containsValue(int[] tree, int x) {
        if (x == -1) return false;
        for (int v : tree) {
            if (v == x) return true;
        }
        return false;
    }
}
