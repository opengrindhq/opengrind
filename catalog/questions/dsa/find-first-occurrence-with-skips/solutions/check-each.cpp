#include <vector>
using namespace std;

class Solution {
public:
    int findFirst(vector<int>& heights, int k, int h) {
        int n = heights.size();
        for (int i = 0; i < n; i++) {
            int height = heights[i];
            if (height == h) return i;
        }
        return -1;
    }
};
