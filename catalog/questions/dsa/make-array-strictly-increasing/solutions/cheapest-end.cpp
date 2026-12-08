#include <algorithm>
#include <climits>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int makeArrayIncreasing(vector<int>& arr1, vector<int>& arr2) {
        vector<long long> values(arr2.begin(), arr2.end());
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());

        // cheapest[last] is the fewest changes so far, when the array ends with the value last.
        map<long long, int> cheapest = {{-1, 0}};
        for (int x : arr1) {
            map<long long, int> after;
            auto relax = [&after](long long value, int ops) {
                auto it = after.find(value);
                if (it == after.end() || ops < it->second) {
                    after[value] = ops;
                }
            };
            for (const auto& [last, ops] : cheapest) {
                if (x > last) {
                    relax(x, ops);
                }
                auto it = upper_bound(values.begin(), values.end(), last);
                if (it != values.end()) {
                    relax(*it, ops + 1);
                }
            }
            cheapest = after;
            if (cheapest.empty()) {
                return -1;
            }
        }
        int best = INT_MAX;
        for (const auto& [last, ops] : cheapest) {
            best = min(best, ops);
        }
        return best;
    }
};
