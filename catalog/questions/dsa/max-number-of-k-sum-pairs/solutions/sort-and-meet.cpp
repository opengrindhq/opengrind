#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxOperations(vector<int>& nums, int k) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int low = 0, high = (int)ordered.size() - 1;
        int operations = 0;
        while (low < high) {
            int small = ordered[low], large = ordered[high];
            int total = small + large;
            if (total == k) {
                operations++;
                low++;
                high--;
            } else if (total < k) {
                low++;  // small is short of k even with the largest number left
            } else {
                high--;  // large is over k even with the smallest number left
            }
        }
        return operations;
    }
};
