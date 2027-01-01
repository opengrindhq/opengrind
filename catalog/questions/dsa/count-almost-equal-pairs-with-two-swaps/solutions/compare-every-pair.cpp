#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countAlmostEqualPairs(vector<int>& nums) {
        size_t width = to_string(*max_element(nums.begin(), nums.end())).size();
        vector<unordered_set<int>> reachable;
        for (int x : nums) reachable.push_back(reach(x, width));
        int count = 0;
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            for (size_t j = i + 1; j < nums.size(); j++) {
                bool shared = false;
                for (int z : reachable[i]) {
                    if (reachable[j].count(z)) {
                        shared = true;
                        break;
                    }
                }
                if (shared) count++;
            }
        }
        return count;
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
