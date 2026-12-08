class Solution {
    public int thirdInvestment(int a, int b, int totalProfit, int cShare) {
        long numerator = 2L * cShare * ((long) a + b);
        return (int) (numerator / (totalProfit - cShare));
    }
}
