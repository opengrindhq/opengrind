class Solution {
    public int pivotInteger(int n) {
        long grandTotal = (long) n * (n + 1) / 2;
        long root = (long) Math.sqrt((double) grandTotal);
        while (root * root > grandTotal) {
            root--;
        }
        while ((root + 1) * (root + 1) <= grandTotal) {
            root++;
        }
        return root * root == grandTotal ? (int) root : -1;
    }
}
