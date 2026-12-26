#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canBeEqual(vector<int>& target, vector<int>& arr) {
        vector<int> sorted_target = target;
        vector<int> sorted_arr = arr;
        sort(sorted_target.begin(), sorted_target.end());
        sort(sorted_arr.begin(), sorted_arr.end());
        for (size_t i = 0; i < sorted_target.size(); i++) {
            if (sorted_target[i] != sorted_arr[i]) return false;
        }
        return true;
    }
};
