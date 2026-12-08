#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubsequence(vector<int>& arr, int difference) {
        unordered_map<int, int> longestEndingAt;
        int best = 0;
        for (int x : arr) {
            // The chain before x ends at x - difference, if that value appeared earlier.
            auto found = longestEndingAt.find(x - difference);
            int length = (found == longestEndingAt.end() ? 0 : found->second) + 1;
            longestEndingAt[x] = max(longestEndingAt[x], length);
            best = max(best, length);
        }
        return best;
    }
};
