#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int partitionArray(vector<int>& nums, int k) {
        vector<int> sorted(nums);
        sort(sorted.begin(), sorted.end());
        int groups = 0;
        int start = 0;
        bool open = false;
        for (int x : sorted) {
            if (!open || x - start > k) {
                groups++;
                start = x;
                open = true;
            }
        }
        return groups;
    }
};
