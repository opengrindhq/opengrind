class Solution {
    public long flowerGame(int n, int m) {
        // Ana wins exactly when x + y is odd: odd x with even y, or even x with odd y.
        long oddN = (n + 1) / 2, evenN = n / 2;
        long oddM = (m + 1) / 2, evenM = m / 2;
        return oddN * evenM + evenN * oddM;
    }
}
