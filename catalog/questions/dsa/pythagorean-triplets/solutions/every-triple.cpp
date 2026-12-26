#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasPythagoreanTriplet(vector<int>& nums) {
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    // The three values in increasing order, so c is the largest.
                    int three[3] = {nums[i], nums[j], nums[k]};
                    sort(three, three + 3);
                    int a = three[0], b = three[1], c = three[2];
                    int total = a * a + b * b;
                    int target = c * c;
                    if (total == target) return true;
                }
            }
        }
        return false;
    }
};
