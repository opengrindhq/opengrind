#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasPythagoreanTriplet(vector<int>& nums) {
        int n = nums.size();
        vector<int> squares(n);
        for (int i = 0; i < n; i++) squares[i] = nums[i] * nums[i];
        sort(squares.begin(), squares.end());
        for (int k = n - 1; k >= 2; k--) {
            int target = squares[k];
            int i = 0, j = k - 1;
            while (i < j) {
                int low = squares[i], high = squares[j];
                int total = low + high;
                if (total == target) return true;
                if (total < target) i++;
                else j--;
            }
        }
        return false;
    }
};
