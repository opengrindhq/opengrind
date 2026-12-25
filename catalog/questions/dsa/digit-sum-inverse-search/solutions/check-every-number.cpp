#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> digitSumInverse(long long n) {
        vector<long long> answers;
        for (long long x = 1; x < n; x++) {
            long long digitSum = 0;
            for (long long y = x; y > 0; y /= 10) digitSum += y % 10;
            long long total = x + digitSum;
            if (total == n) answers.push_back(x);
        }
        if (answers.empty()) answers.push_back(-1);
        return answers;
    }
};
