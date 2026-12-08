#include <vector>
#include <numeric>
using namespace std;

class Solution {
public:
    int countFairIndexes(vector<int>& a, vector<int>& b) {
        long long totalA = accumulate(a.begin(), a.end(), 0LL);
        long long totalB = accumulate(b.begin(), b.end(), 0LL);
        if (totalA != totalB || totalA % 2 != 0) return 0;
        long long half = totalA / 2;
        long long leftA = 0, leftB = 0;
        int count = 0;
        for (size_t k = 0; k + 1 < a.size(); k++) {
            leftA += a[k];
            leftB += b[k];
            if (leftA == half && leftB == half) count++;
        }
        return count;
    }
};
