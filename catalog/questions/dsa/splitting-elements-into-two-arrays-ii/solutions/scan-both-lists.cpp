#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultArray(vector<int>& nums) {
        vector<int> arr1{nums[0]}, arr2{nums[1]};
        for (int i = 2; i < (int)nums.size(); i++) {
            int x = nums[i];
            int big1 = 0, big2 = 0;
            for (int y : arr1) {
                if (y > x) big1++;
            }
            for (int y : arr2) {
                if (y > x) big2++;
            }
            if (big1 > big2 || (big1 == big2 && arr1.size() <= arr2.size())) {
                arr1.push_back(x);
            } else {
                arr2.push_back(x);
            }
        }
        arr1.insert(arr1.end(), arr2.begin(), arr2.end());
        return arr1;
    }
};
