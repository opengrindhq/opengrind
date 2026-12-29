#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countSmallerLeft(vector<int>& arr, int k) {
        int target = arr[k];
        vector<int> left(arr.begin(), arr.begin() + k);
        sort(left.begin(), left.end());
        int count = 0;
        for (int value : left) {
            if (value >= target) {
                break;
            }
            count++;
        }
        return count;
    }
};
