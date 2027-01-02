class Solution {
    public int maxContainers(int n, int w, int maxWeight) {
        int cells = n * n;
        int allowed = maxWeight / w;
        int most = Math.min(cells, allowed);
        return most;
    }
}
