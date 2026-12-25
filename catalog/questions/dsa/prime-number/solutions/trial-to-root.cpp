using namespace std;

class Solution {
public:
    bool isPrime(int n) {
        if (n < 2) return false;
        int d = 2;
        while (d * d <= n) {
            int partner = n / d;
            int remainder = n - d * partner;  // the same as n % d
            if (remainder == 0) return false;
            d++;
        }
        return true;
    }
};
