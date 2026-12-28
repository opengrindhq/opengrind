class Solution {
    public long flowerGame(int n, int m) {
        // Ana takes the last flower exactly when x + y is odd: odd x with even y, or even x with odd y.
        long oddX = (n + 1) / 2, evenX = n / 2;
        long oddY = (m + 1) / 2, evenY = m / 2;
        return oddX * evenY + evenX * oddY;
    }
}
