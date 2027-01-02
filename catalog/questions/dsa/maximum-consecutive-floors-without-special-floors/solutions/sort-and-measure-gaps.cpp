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
            int plain = cur - prev - 1;
            best = max(best, plain);
            prev = cur;
        }
        return best;
    }
};
