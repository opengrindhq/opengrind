class Solution {
    public int countRegistrations(int districts, int letters, int[] digits) {
        long k = digits.length;
        long codes = Math.min((long) districts, k * k);
        return (int) (codes * letters * letters * k * k * k * k);
    }
}
