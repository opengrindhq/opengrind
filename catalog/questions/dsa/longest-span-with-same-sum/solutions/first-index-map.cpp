#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSpan(vector<int>& a1, vector<int>& a2) {
        unordered_map<int, int> first;  // each total's first position
        first[0] = -1;                  // 0 comes before the arrays
        int total = 0, best = 0;
        for (int k = 0; k < (int)a1.size(); k++) {
            int gain = a1[k] - a2[k];
            total += gain;
            int length = 0;
            auto it = first.find(total);
            if (it != first.end()) {
                int before = it->second;
                length = k - before;  // the gains after before, up to k, cancel out
            } else {
                first[total] = k;  // only the first position, never a later one
            }
            best = max(best, length);
        }
        return best;
    }
};
