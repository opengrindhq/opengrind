#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minReplacements(vector<int>& arr, int k) {
        int kept = 0;
        for (int r = 0; r < k; r++) {
            unordered_map<int, int> counts;
            int best = 0;
            for (int i = r; i < (int)arr.size(); i += k) {
                best = max(best, ++counts[arr[i]]);
            }
            kept += best;
        }
        return (int)arr.size() - kept;
    }
};
