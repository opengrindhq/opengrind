#include <algorithm>
#include <cstdlib>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(vector<int>& nums) {
        vector<int> sorted = nums;
        sort(sorted.begin(), sorted.end());
        long long target = sorted[nums.size() / 2];
        long long best = -1;
        for (long long y : palindromesNear(target)) {
            long long cost = 0;
            for (long long x : nums) {
                long long distance = llabs(x - y);
                cost += distance;
            }
            if (best < 0 || cost < best) best = cost;
        }
        return best;
    }

private:
    // Always holds the nearest palindrome on each side of target, plus a few farther out that do no harm.
    vector<long long> palindromesNear(long long target) {
        const long long limit = 1000000000LL;
        string digits = to_string(target);
        int length = (int)digits.size();
        bool odd = length % 2 == 1;
        long long half = stoll(digits.substr(0, (length + 1) / 2));
        long long p10 = 1;
        for (int i = 1; i < length; i++) p10 *= 10;
        // The palindromes where the number of digits changes: 99, 999 and 1001 for a target of three digits.
        set<long long> found = {p10 - 1, p10 * 10 - 1, p10 * 10 + 1};
        for (long long h = half - 1; h <= half + 1; h++) {
            if (h <= 0) continue;
            string front = to_string(h);
            string back = odd ? front.substr(0, front.size() - 1) : front;
            reverse(back.begin(), back.end());
            long long palindrome = stoll(front + back);
            found.insert(palindrome);
        }
        vector<long long> result;
        for (long long c : found) {
            if (c >= 1 && c < limit) result.push_back(c);
        }
        return result;
    }
};
