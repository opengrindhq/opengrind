#include <vector>
using namespace std;

class Solution {
public:
    vector<int> repeatedRangeSums(vector<int>& nums, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        long long n = nums.size();
        vector<int> answers;
        for (auto& query : queries) {
            long long l = query[0], r = query[1];
            long long total = 0;
            for (long long pos = l; pos <= r; pos++) {
                total += nums[(pos - 1) % n];
            }
            answers.push_back((int)(total % MOD));
        }
        return answers;
    }
};
