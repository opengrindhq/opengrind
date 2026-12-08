#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kIncreasing(vector<int>& arr, int k) {
        int n = arr.size();
        int kept = 0;
        for (int start = 0; start < k; ++start) {
            vector<int> tails;  // tails[j] is the smallest last value of a kept run of length j + 1
            for (int i = start; i < n; i += k) {
                auto it = upper_bound(tails.begin(), tails.end(), arr[i]);
                if (it == tails.end()) {
                    tails.push_back(arr[i]);
                } else {
                    *it = arr[i];
                }
            }
            kept += tails.size();
        }
        return n - kept;
    }
};
