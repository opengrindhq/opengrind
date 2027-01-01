#include <algorithm>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countAlmostEqualPairs(vector<int>& nums) {
        size_t width = to_string(*max_element(nums.begin(), nums.end())).size();
        unordered_map<int, long long> seen;
        unordered_map<int, unordered_set<int>> holders;
        long long count = 0;
        for (int x : nums) {
            unordered_set<int> reachable = reach(x, width);
            unordered_set<int> earlier;
            for (int z : reachable) {
                auto it = holders.find(z);
                if (it == holders.end()) continue;
                for (int v : it->second) earlier.insert(v);
            }
            long long found = 0;
            for (int v : earlier) found += seen[v];
            count += found;
            seen[x] += 1;
            for (int z : reachable) holders[z].insert(x);
        }
        return (int)count;
    }

private:
    unordered_set<int> reach(int x, size_t width) {
        string digits = to_string(x);
        digits = string(width - digits.size(), '0') + digits;
        unordered_set<int> values = {x};
        for (size_t a = 0; a < digits.size(); a++) {
            for (size_t b = a + 1; b < digits.size(); b++) {
                string swapped = digits;
                swap(swapped[a], swapped[b]);
                values.insert(stoi(swapped));
            }
        }
        return values;
    }
};
