#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRepaints(vector<int>& color) {
        int mismatches = 0;
        for (int i = 0; i < (int)color.size(); i++) {
            if (color[i] != i % 2) mismatches++;
        }
        return min(mismatches, (int)color.size() - mismatches);
    }
};
