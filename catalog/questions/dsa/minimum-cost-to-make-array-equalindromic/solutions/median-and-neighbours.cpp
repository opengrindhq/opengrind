#include <algorithm>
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
            for (int x : nums) cost += (x > y) ? (x - y) : (y - x);
            if (best < 0 || cost < best) best = cost;
        }
        return best;
    }

private:
    vector<long long> palindromesNear(long long x) {
        const long long limit = 1000000000LL;
        string s = to_string(x);
        int length = (int)s.size();
        bool odd = length % 2 == 1;
        long long half = stoll(s.substr(0, (length + 1) / 2));
        long long p10 = 1;
        for (int i = 1; i < length; i++) p10 *= 10;
        set<long long> found = {p10 - 1, p10 * 10 - 1, p10 * 10 + 1};
        for (long long h = half - 1; h <= half + 1; h++) {
            if (h <= 0) continue;
            string t = to_string(h);
            string mirror = odd ? t.substr(0, t.size() - 1) : t;
            reverse(mirror.begin(), mirror.end());
            found.insert(stoll(t + mirror));
        }
        vector<long long> result;
        for (long long c : found) {
            if (c >= 1 && c < limit) result.push_back(c);
        }
        return result;
    }
};
