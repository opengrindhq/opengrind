#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAfterRangeIncrements(int n, vector<vector<int>>& operations) {
        vector<int> arr(n + 1, 0);
        for (auto& op : operations) {
            int l = op[0], r = op[1];
            for (int i = l; i <= r; i++) {
                arr[i] += 1;
            }
        }
        return *max_element(arr.begin() + 1, arr.end());
    }
};
