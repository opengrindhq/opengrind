#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> transformAfterK(vector<int>& arr, int k) {
        vector<long long> res(arr.begin(), arr.end());
        if (k == 0) return res;
        if (k % 2 == 1) {
            long long mx = *max_element(arr.begin(), arr.end());
            for (auto& x : res) x = mx - x;
        } else {
            long long mn = *min_element(arr.begin(), arr.end());
            for (auto& x : res) x -= mn;
        }
        return res;
    }
};
