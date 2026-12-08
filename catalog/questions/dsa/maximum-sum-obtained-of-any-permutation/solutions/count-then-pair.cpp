#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumRangeQuery(vector<int>& nums, vector<vector<int>>& requests) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<long long> change(n + 1, 0);
        for (const vector<int>& request : requests) {
            change[request[0]] += 1;
            change[request[1] + 1] -= 1;
        }
        vector<long long> counts;
        long long running = 0;
        for (int i = 0; i < n; i++) {
            running += change[i];
            counts.push_back(running);
        }
        sort(counts.begin(), counts.end(), greater<long long>());
        vector<int> values(nums);
        sort(values.begin(), values.end(), greater<int>());
        long long total = 0;
        for (int i = 0; i < n; i++) {
            total = (total + (long long)values[i] * counts[i]) % MOD;
        }
        return (int)total;
    }
};
