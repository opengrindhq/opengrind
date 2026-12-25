using namespace std;

class Solution {
public:
    bool isPrime(int n) {
        if (n < 2) return false;
        for (int d = 2; d < n; d++) {
            int remainder = n % d;
            if (remainder == 0) return false;
        }
        return true;
    }
};
