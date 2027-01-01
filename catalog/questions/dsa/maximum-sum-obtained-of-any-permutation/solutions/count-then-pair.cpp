#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumRangeQuery(vector<int>& nums, vector<vector<int>>& requests) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        // change[i] is how much the count differs from position i - 1 to position i. One extra box past the end.
        vector<long long> change(n + 1, 0);
        for (const vector<int>& request : requests) {
            int start = request[0], end = request[1];
            int past = end + 1;  // the first position the request doesn't cover
            change[start] += 1;
            change[past] -= 1;
        }
        vector<long long> counts;  // how many requests cover each position
        long long running = 0;
        for (int i = 0; i < n; i++) {
            running += change[i];
            counts.push_back(running);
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
