using namespace std;

class Solution {
public:
    double profitFromPartialSale(int x, int y, int k, int p) {
        return (double)k * y * p / (100.0 * x);
    }
};
