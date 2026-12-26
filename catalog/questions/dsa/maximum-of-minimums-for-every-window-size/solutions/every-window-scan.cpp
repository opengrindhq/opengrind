#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxOfMins(vector<int>& arr) {
        int n = arr.size();
        const long long NONE = -1000000000000000000LL;
        vector<long long> best(n + 1, NONE);
        for (int start = 0; start < n; start++) {
            int low = arr[start];
            for (int end = start; end < n; end++) {
                low = min(low, arr[end]);
                int size = end - start + 1;
                if (low > best[size]) best[size] = low;
            }
        }
        return vector<int>(best.begin() + 1, best.end());
    }
};
