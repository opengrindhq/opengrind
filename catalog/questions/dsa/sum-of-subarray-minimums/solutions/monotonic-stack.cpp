#include <vector>
using namespace std;

class Solution {
public:
    int sumSubarrayMins(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        int n = arr.size();
        // left[i]: how many starts arr[i] can pair with, back to the nearest strictly smaller value.
        // right[i]: how many ends it can pair with, on to the nearest smaller-or-equal value.
        // The tie rule gives each piece exactly one owner: its rightmost smallest value.
        vector<int> left(n), right(n);
        vector<int> stack;
        for (int i = 0; i < n; i++) {
            while (!stack.empty() && arr[stack.back()] >= arr[i]) stack.pop_back();
            int before = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
            int starts = i - before;
            left[i] = starts;
        }
        stack.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!stack.empty() && arr[stack.back()] > arr[i]) stack.pop_back();
            int after = stack.empty() ? n : stack.back();
            stack.push_back(i);
            int ends = after - i;
            right[i] = ends;
        }
        long long total = 0;
        for (int k = 0; k < n; k++) {
            long long pieces = (long long)left[k] * right[k];  // any of its starts with any of its ends
            long long added = arr[k] * pieces;
            total = (total + added) % MOD;
        }
        return (int)total;
    }
};
