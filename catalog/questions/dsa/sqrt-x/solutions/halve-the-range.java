class Solution {
    public int mySqrt(int x) {
        long low = 0, high = x, answer = 0;
        while (low <= high) {
            long mid = (low + high) / 2;
            long square = mid * mid;
            if (square <= x) {
                answer = mid;
                low = mid + 1;
            } else {
                high = mid - 1;
            }
        }
        return (int) answer;
    }
}
