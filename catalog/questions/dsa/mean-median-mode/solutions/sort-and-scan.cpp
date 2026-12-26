#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> meanMedianMode(vector<int>& nums) {
        long long n = nums.size();
        long long total = 0;
        for (int x : nums) total += x;
        vector<int> s = nums;
        sort(s.begin(), s.end());
        long long g = gcd(total, n);
        long long medP, medQ;
        if (n % 2 == 1) {
            medP = s[n / 2];
            medQ = 1;
        } else {
            long long pair = (long long)s[n / 2 - 1] + s[n / 2];
            long long h = gcd(pair, 2LL);
            medP = pair / h;
            medQ = 2 / h;
        }
        int bestMode = s[0];
        long long bestCount = 0;
        size_t i = 0;
        while (i < s.size()) {
            size_t j = i;
            while (j < s.size() && s[j] == s[i]) j++;
            long long count = (long long)(j - i);
            if (count > bestCount) {
                bestCount = count;
                bestMode = s[i];
            }
            i = j;
        }
        return {(int)(total / g), (int)(n / g), (int)medP, (int)medQ, bestMode};
    }
};
