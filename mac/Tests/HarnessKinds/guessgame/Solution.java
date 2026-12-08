class Solution extends GuessGame {
    public int guessNumber(int n) {
        int lo = 1, hi = n;
        while (true) {
            int mid = (lo + hi) / 2;
            int r = guess(mid);
            if (r == 0) return mid;
            if (r < 0) hi = mid - 1;
            else lo = mid + 1;
        }
    }
}
