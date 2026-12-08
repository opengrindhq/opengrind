class Solution {
    public double finalAmount(double principal, double rate, int periods) {
        return principal * Math.pow(1 + rate / 100.0, periods);
    }
}
