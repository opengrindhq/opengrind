#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSpan(vector<int>& a1, vector<int>& a2) {
        unordered_map<int, int> first;
        first[0] = -1;
        int total = 0, best = 0;
        for (int k = 0; k < (int)a1.size(); k++) {
            total += a1[k] - a2[k];
            auto it = first.find(total);
            if (it != first.end()) {
                best = max(best, k - it->second);
            } else {
                first[total] = k;
            }
        }
        return best;
    }
};
