#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int partitionArray(vector<int>& nums, int k) {
        vector<int> ordered(nums);
        sort(ordered.begin(), ordered.end());
        int groups = 0;
        int start = 0; // the first number of the open group, which is its smallest
        bool open = false;
        for (int x : ordered) {
            int gap = x - start;
            if (!open || gap > k) {
                groups++;
                start = x;
                open = true;
            }
        }
        return groups;
    }
};
