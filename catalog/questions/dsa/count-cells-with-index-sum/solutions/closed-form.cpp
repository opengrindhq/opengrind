#include <algorithm>
using namespace std;

class Solution {
public:
    long long countCells(long long n, long long q) {
        long long low = max(1LL, q - n);
        long long high = min(n, q - 1);
        return high - low + 1;
    }
};
