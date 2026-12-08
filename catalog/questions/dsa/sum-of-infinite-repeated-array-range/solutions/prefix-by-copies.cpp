#include <vector>
using namespace std;

class Solution {
public:
    vector<int> repeatedRangeSums(vector<int>& nums, vector<vector<int>>& queries) {
        const long long mod = 1000000007LL;
        long long n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (long long i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        long long copySum = prefix[n];
        auto upto = [&](long long x) {
            long long copies = x / n, rem = x % n;
            return ((copies % mod) * (copySum % mod) + prefix[rem]) % mod;
        };
        vector<int> out;
        for (auto& q : queries) {
            long long ans = (upto(q[1]) - upto(q[0] - 1)) % mod;
            if (ans < 0) ans += mod;
            out.push_back((int)ans);
        }
        return out;
    }
};
