using namespace std;

class Solution {
public:
    long long factorial(int n) {
        long long product = 1;
        for (int i = 2; i <= n; i++) {
            product *= i;
        }
        return product;
    }
};
