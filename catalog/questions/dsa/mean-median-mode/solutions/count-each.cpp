#include <algorithm>
#include <numeric>
#include <set>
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
        // Brute force: count each different value by reading the whole list.
        for (int x : set<int>(nums.begin(), nums.end())) {
            long long count = 0;
            for (int y : nums) {
                if (y == x) count++;
            }
            if (count > bestCount) {
                bestCount = count;
                bestMode = x;
            }
        }
        return {(int)(total / g), (int)(n / g), (int)medP, (int)medQ, bestMode};
    }
};
