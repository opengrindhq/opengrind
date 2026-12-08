#include <algorithm>
using namespace std;

class Solution {
public:
    long long maxUsablePens(long long n, long long r, long long k, long long c) {
        return min(n, (r + n * k) / (c + k));
    }
};
