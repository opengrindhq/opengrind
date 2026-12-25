#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubsequence(vector<int>& arr, int difference) {
        // longestEndingAt maps each value seen to the longest chain that ends at it.
        unordered_map<int, int> longestEndingAt;
        int best = 0;
        for (int x : arr) {
            int wanted = x - difference;  // the only value that can come just before x
            auto found = longestEndingAt.find(wanted);
            int before = found == longestEndingAt.end() ? 0 : found->second;  // 0 when it hasn't appeared yet
            int length = before + 1;
            int kept = longestEndingAt[x];  // an earlier copy of x may have a length already
            longestEndingAt[x] = max(kept, length);
            best = max(best, length);
        }
        return best;
    }
};
