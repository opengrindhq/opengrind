#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int specialArray(vector<int>& nums) {
        int n = nums.size();
        // Tally each value, folding anything above n into the last slot.
        vector<int> bucket(n + 1, 0);
        for (int v : nums) bucket[min(v, n)]++;
        int atLeast = 0;
        // Walk x down from n, keeping a running count of values at least x.
        for (int x = n; x >= 0; x--) {
            atLeast += bucket[x];
            if (atLeast == x) return x;
        }
        return -1;
    }
};
