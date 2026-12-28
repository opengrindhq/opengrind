#include <vector>
using namespace std;

class Solution {
public:
    bool hasWindowWithSum(vector<int>& arr, int k, int target) {
        long long first = 0;  // the only run added up in full
        for (int i = 0; i < k; i++) first += arr[i];
        if (first == target) return true;
        long long window = first;
        for (int end = k; end < (int)arr.size(); end++) {
            int entering = arr[end];
            int leaving = arr[end - k];
            window += entering - leaving;
            if (window == target) return true;
        }
        return false;
    }
};
