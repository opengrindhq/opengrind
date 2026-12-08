#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxConsecutive(int bottom, int top, vector<int>& special) {
        vector<int> floors = special;
        sort(floors.begin(), floors.end());
        floors.push_back(top + 1);
        int best = 0, prev = bottom - 1;
        for (int cur : floors) {
            best = max(best, cur - prev - 1);
            prev = cur;
        }
        return best;
    }
};
