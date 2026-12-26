#include <vector>
using namespace std;

class Solution {
public:
    vector<int> repeatedRangeSums(vector<int>& nums, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        long long n = nums.size();
        // prefix[k] is the sum of the first k values of nums.
        vector<long long> prefix(n + 1, 0);
        for (long long i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        long long copySum = prefix[n];
        // The sum of positions 1 to x, reduced.
        auto upto = [&](long long x) {
            long long copies = x / n, rem = x % n;
            long long leftover = prefix[rem];
            long long total = (copies % MOD) * (copySum % MOD) + leftover;
            return total % MOD;
        };
        vector<int> answers;
        for (auto& query : queries) {
            long long l = query[0], r = query[1];
            long long upToR = upto(r);
            long long beforeL = upto(l - 1);
            long long answer = (upToR - beforeL) % MOD;
            if (answer < 0) answer += MOD;
            answers.push_back((int)answer);
        }
        return answers;
    }
};
