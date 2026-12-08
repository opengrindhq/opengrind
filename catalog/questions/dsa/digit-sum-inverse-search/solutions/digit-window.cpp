#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> digitSumInverse(long long n) {
        // An answer x is at least n minus 9 times the number of digits of n.
        long long digits = to_string(n).size();
        long long low = max(1LL, n - 9 * digits);
        vector<long long> answers;
        for (long long x = low; x < n; x++) {
            long long sum = 0;
            for (long long y = x; y > 0; y /= 10) sum += y % 10;
            if (x + sum == n) answers.push_back(x);
        }
        if (answers.empty()) answers.push_back(-1);
        return answers;
    }
};
