#include <string>
using namespace std;

class Solution {
public:
    bool kthChildGender(int n, long long k) {
        // The parent of index i is i / 2. An odd index is a second child, whose
        // flag is a flip of its parent's. Index 0 is always true.
        long long index = k - 1;
        int flips = 0;
        while (index > 0) {
            flips += index & 1;
            index >>= 1;
        }
        return flips % 2 == 0;
    }
};
