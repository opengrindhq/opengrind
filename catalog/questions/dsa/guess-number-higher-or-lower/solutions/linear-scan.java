class Solution extends GuessGame {
    public int guessNumber(int n) {
        for (int num = 1; num <= n; num++) {
            int reply = guess(num);
            if (reply == 0) return num;
        }
        return -1;  // never reached: the secret is from 1 to n
    }
}
