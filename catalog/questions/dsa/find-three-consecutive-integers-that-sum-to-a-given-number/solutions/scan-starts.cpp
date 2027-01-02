#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> sumOfThree(long long num) {
        for (long long start = -1; start < num; start++) {
            long long total = start + (start + 1) + (start + 2);
            if (total == num) return {start, start + 1, start + 2};
            if (total > num) return {};
        }
        return {};
    }
};
