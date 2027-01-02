#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMoves(vector<int>& nums, int k, int maxChanges) {
        int n = nums.size();
        int created = min(k, maxChanges);
        long long best = LLONG_MAX;
        for (int a = 0; a < n; a++) {
            // A one already in the row costs its distance to a. A created one costs 2: create it beside a, slide it in.
            vector<int> distances(n);
            for (int i = 0; i < n; i++) distances[i] = abs(i - a);
            vector<int> prices;
            for (int i = 0; i < n; i++) if (nums[i] == 1) prices.push_back(distances[i]);
            prices.insert(prices.end(), created, 2);
            sort(prices.begin(), prices.end());
            long long total = 0;
            for (int i = 0; i < k; i++) total += prices[i];
            best = min(best, total);
        }
        return best;
    }
};
