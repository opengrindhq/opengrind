#include <algorithm>
#include <climits>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int makeArrayIncreasing(vector<int>& arr1, vector<int>& arr2) {
        // cheapest[last] is the fewest changes so far, when the array ends with the value last.
        map<int, int> cheapest = {{-1, 0}};
        for (int x : arr1) {
            map<int, int> after;
            auto relax = [&after](int value, int ops) {
                auto it = after.find(value);
                if (it == after.end() || ops < it->second) {
                    after[value] = ops;
                }
            };
            for (const auto& [last, ops] : cheapest) {
                if (x > last) {
                    relax(x, ops);
                }
                for (int value : arr2) {
                    if (value > last) {
                        relax(value, ops + 1);
                    }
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
