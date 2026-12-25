#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countRegistrations(int districts, int letters, vector<int>& digits) {
        long long k = digits.size();
        // What one district can issue, whatever its code is.
        long long series = letters * letters;
        long long numbers = 1;
        for (int place = 0; place < 4; place++) {
            numbers *= k;
        }
        long long share = series * numbers;
        // Only k * k two-digit codes exist, and no two districts share one.
        long long pool = k * k;
        long long codes = min((long long)districts, pool);
        long long total = codes * share;
        return (int)total;
    }
};
