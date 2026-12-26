#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxOfMins(vector<int>& arr) {
        int n = arr.size();
        const long long NONE = -1000000000000000000LL;
        vector<int> left(n, -1), right(n, n);
        vector<int> stack;
        for (int i = 0; i < n; i++) {
            while (!stack.empty() && arr[stack.back()] >= arr[i]) {
                right[stack.back()] = i;
                stack.pop_back();
            }
            left[i] = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
        }
        vector<long long> best(n + 2, NONE);
        for (int i = 0; i < n; i++) {
            int first = left[i] + 1;
            int last = right[i] - 1;
            int span = last - first + 1;
            best[span] = max(best[span], (long long)arr[i]);
        }
        for (int k = n - 1; k >= 1; k--) {
            long long longer = best[k + 1];
            best[k] = max(best[k], longer);
        }
        return vector<int>(best.begin() + 1, best.begin() + n + 1);
    }
};
