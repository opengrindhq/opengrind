#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> prevPermOpt1(vector<int>& arr) {
        int n = (int)arr.size();
        vector<int> best;  // empty until a smaller list is found
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                vector<int> candidate = arr;
                swap(candidate[i], candidate[j]);
                // Only a swap that puts a smaller value first makes the list smaller.
                if (arr[i] > arr[j]) {
                    if (best.empty() || candidate > best) best = candidate;
                }
            }
        }
        return best.empty() ? arr : best;
    }
};
