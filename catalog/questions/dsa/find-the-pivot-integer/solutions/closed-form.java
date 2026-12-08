class Solution {
    public int pivotInteger(int n) {
        long total = (long) n * (n + 1) / 2;
        long root = (long) Math.sqrt((double) total);
        while (root * root > total) {
            root--;
        }
        while ((root + 1) * (root + 1) <= total) {
            root++;
        }
        return root * root == total ? (int) root : -1;
    }
}
