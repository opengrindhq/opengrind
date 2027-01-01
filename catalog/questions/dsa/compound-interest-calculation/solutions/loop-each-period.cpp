using namespace std;

class Solution {
public:
    double finalAmount(double principal, double rate, int periods) {
        double amount = principal;
        for (int period = 1; period <= periods; period++) {
            double interest = amount * rate / 100;
            amount += interest;
        }
        return amount;
    }
};
