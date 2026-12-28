#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minConnectCost(vector<int>& servers) {
        vector<int> ordered = servers;
        sort(ordered.begin(), ordered.end());
        int total = 0;
        for (size_t i = 1; i < ordered.size(); i++) {
            int left = ordered[i - 1], right = ordered[i];
            int gap = right - left;  // one link must cross from left to right
            total += gap;
        }
        return total;
    }
};
