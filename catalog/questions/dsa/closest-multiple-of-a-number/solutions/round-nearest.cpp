#include <algorithm>
using namespace std;

class Solution {
public:
    int closestMultiple(int n, int m) {
        long long q = n / m;
        if (n % m < 0) q--;
        long long lo = q * m;
        long long hi = lo + m;
        if (n - lo <= hi - n) return (int)lo;
        return (int)hi;
    }
};
