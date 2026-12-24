#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pourWater(vector<int>& heights, int volume, int k) {
        vector<int> level = heights;
        int n = level.size();
        for (int unit = 1; unit <= volume; unit++) {
            int here = level[k];
            int left = k, i = k;
            while (i > 0 && level[i - 1] <= level[i]) {
                i--;
                if (level[i] < level[left]) left = i;
            }
            int right = k, j = k;
            while (j < n - 1 && level[j + 1] <= level[j]) {
                j++;
                if (level[j] < level[right]) right = j;
            }
            int leftLow = level[left], rightLow = level[right];
            int spot = k;
            if (leftLow < here) spot = left;
            else if (rightLow < here) spot = right;
            level[spot]++;
        }
        return level;
    }
};
