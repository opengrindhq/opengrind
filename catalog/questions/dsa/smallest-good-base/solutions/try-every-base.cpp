#include <string>
using namespace std;

class Solution {
public:
    string smallestGoodBase(string n) {
        long long limit = stoll(n);
        for (long long base = 2; base < limit; base++) {
            long long rest = limit;
            bool allOnes = true;
            while (rest > 0) {
                long long digit = rest % base;
                if (digit != 1) {
                    allOnes = false;
                    break;
                }
                rest /= base;
            }
            if (allOnes) return to_string(base);
        }
        return to_string(limit - 1);
    }
};
