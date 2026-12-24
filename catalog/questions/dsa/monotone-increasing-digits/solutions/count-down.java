class Solution {
    public int monotoneIncreasingDigits(int n) {
        int x = n;
        while (true) {
            String digits = String.valueOf(x);
            int drop = 1;  // walks to the first digit smaller than the one before it, or past the end
            while (drop < digits.length() && digits.charAt(drop - 1) <= digits.charAt(drop)) {
                drop++;
            }
            if (drop == digits.length()) {
                return x;
            }
            x--;
        }
    }
}
