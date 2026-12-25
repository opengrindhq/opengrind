#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> digitSumInverse(long long n) {
        // An answer x sits below n by exactly its digit sum. It has no more digits than n,
        // and a digit is at most 9, so the gap is at most 9 for each digit of n.
        long long digits = to_string(n).size();
        long long maxGap = 9 * digits;
        long long low = max(1LL, n - maxGap);
        vector<long long> answers;
        for (long long x = low; x < n; x++) {
            long long digitSum = 0;
            for (long long y = x; y > 0; y /= 10) digitSum += y % 10;
            long long total = x + digitSum;
            if (total == n) answers.push_back(x);
        }
        if (answers.empty()) answers.push_back(-1);
        return answers;
    }
};
