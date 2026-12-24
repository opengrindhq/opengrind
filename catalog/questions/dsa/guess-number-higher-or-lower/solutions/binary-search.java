class Solution extends GuessGame {
    public int guessNumber(int n) {
        long lo = 1, hi = n;
        while (true) {
            long mid = lo + (hi - lo) / 2;
            int reply = guess((int) mid);
            if (reply == 0) return (int) mid;
            if (reply < 0) hi = mid - 1;
            else lo = mid + 1;
        }
    }
}
