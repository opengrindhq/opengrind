#include <string>
using namespace std;

class Solution {
public:
    bool kthChildGender(int n, long long k) {
        long long x = k - 1;
        int ones = 0;
        while (x > 0) {
            ones += x & 1;
            x >>= 1;
        }
        return ones % 2 == 0;
    }
};
