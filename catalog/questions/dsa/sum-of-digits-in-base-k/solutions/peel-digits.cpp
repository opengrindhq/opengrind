using namespace std;

class Solution {
public:
    int sumBase(int n, int k) {
        int total = 0;
        while (n > 0) {
            int digit = n % k;
            total += digit;
            n /= k;
        }
        return total;
    }
};
