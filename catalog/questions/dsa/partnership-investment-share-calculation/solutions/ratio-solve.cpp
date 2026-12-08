class Solution {
public:
    int thirdInvestment(int a, int b, int totalProfit, int cShare) {
        long long numerator = 2LL * cShare * ((long long)a + b);
        return (int)(numerator / (totalProfit - cShare));
    }
};
