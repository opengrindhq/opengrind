#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasPythagoreanTriplet(vector<int>& nums) {
        int n = nums.size();
        vector<int> sq(n);
        for (int i = 0; i < n; i++) sq[i] = nums[i] * nums[i];
        sort(sq.begin(), sq.end());
        for (int k = n - 1; k >= 2; k--) {
            int i = 0, j = k - 1;
            while (i < j) {
                int s = sq[i] + sq[j];
                if (s == sq[k]) return true;
                if (s < sq[k]) i++;
                else j--;
            }
        }
        return false;
    }
};
