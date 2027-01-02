#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kIncreasing(vector<int>& arr, int k) {
        int n = arr.size();
        int kept = 0;
        for (int start = 0; start < k; ++start) {
            // The positions start, start + k, ... form one chain that must not go down.
            vector<int> ends;  // ends[m]: the smallest last value of m + 1 kept values
            for (int i = start; i < n; i += k) {
                int x = arr[i];
                // The first end bigger than x.
                int place = upper_bound(ends.begin(), ends.end(), x) - ends.begin();
                if (place == (int)ends.size()) {
                    ends.push_back(x);
                } else {
                    ends[place] = x;
                }
            }
            kept += ends.size();
        }
        return n - kept;
    }
};
