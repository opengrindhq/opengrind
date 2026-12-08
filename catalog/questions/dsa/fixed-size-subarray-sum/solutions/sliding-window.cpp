#include <vector>
using namespace std;

class Solution {
public:
    bool hasWindowWithSum(vector<int>& arr, int k, int target) {
        long long window = 0;
        for (int i = 0; i < k; i++) window += arr[i];
        if (window == target) return true;
        for (int end = k; end < (int)arr.size(); end++) {
            window += arr[end] - arr[end - k];
            if (window == target) return true;
        }
        return false;
    }
};
