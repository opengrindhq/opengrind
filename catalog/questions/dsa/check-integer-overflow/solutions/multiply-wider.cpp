#include <climits>
using namespace std;

class Solution {
public:
    bool multiplyOverflows(int a, int b) {
        long long product = (long long)a * b;  // Widen first, then multiply.
        return product < INT_MIN || product > INT_MAX;
    }
};
