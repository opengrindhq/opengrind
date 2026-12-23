#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int firstMissingPositive(vector<int>& nums) {
        unordered_set<int> seen;
        for (int x : nums) {
            if (x > 0) {
                seen.insert(x);
            }
        }
        // One of 1 to n + 1 is always missing, so this loop always returns.
        for (int answer = 1; ; answer++) {
            bool found = seen.count(answer) > 0;
            if (!found) {
                return answer;
            }
        }
    }
};
