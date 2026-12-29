#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minSegmentEndSum(vector<int>& nums, vector<int>& targets) {
        const long long INF = 1LL << 60;
        int n = nums.size();
        // before[i]: least total for the first i numbers, cut into the pieces handled so far
        vector<long long> before(n + 1, INF);
        before[0] = 0;
        for (int t : targets) {
            vector<long long> after(n + 1, INF);
            // for each AND value of nums[start..end], the least `before` over the starts that give it
            map<int, long long> leastByAnd;
            for (int end = 0; end < n; end++) {
                int x = nums[end];
                // every stored group takes in x, and a new piece may start at x
                vector<pair<int, long long>> offers;
                for (const auto& entry : leastByAnd) offers.push_back({entry.first & x, entry.second});
                if (before[end] < INF) offers.push_back({x, before[end]});
                leastByAnd.clear();
                for (const auto& offer : offers) {
                    auto it = leastByAnd.find(offer.first);
                    if (it == leastByAnd.end() || offer.second < it->second) leastByAnd[offer.first] = offer.second;
                }
                // this piece ends at nums[end], and its value is that last number
                if (leastByAnd.count(t)) {
                    long long cheapest = leastByAnd[t];
                    long long total = cheapest + x;
                    after[end + 1] = total;
                }
            }
            before = after;
        }
        return before[n] < INF ? (int)before[n] : -1;
    }
};
