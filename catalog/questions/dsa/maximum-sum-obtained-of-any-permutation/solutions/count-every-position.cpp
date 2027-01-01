#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumRangeQuery(vector<int>& nums, vector<vector<int>>& requests) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        vector<long long> counts(n, 0);  // how many requests cover each position
        for (const vector<int>& request : requests) {
            int start = request[0], end = request[1];
            for (int position = start; position <= end; position++) {
                counts[position] += 1;
            }
        }
        vector<long long> busiest(counts);  // the same counts, largest first
        sort(busiest.begin(), busiest.end(), greater<long long>());
        vector<int> values(nums);
        sort(values.begin(), values.end(), greater<int>());
        long long total = 0;
        for (int i = 0; i < n; i++) {
            long long value = values[i];
            long long count = busiest[i];
            long long product = value * count;
            total = (total + product) % MOD;
        }
        return (int)total;
    }
};
