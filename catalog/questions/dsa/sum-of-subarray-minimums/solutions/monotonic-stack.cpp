#include <vector>
using namespace std;

class Solution {
public:
    int sumSubarrayMins(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        int n = arr.size();
        // left[i]: starts that can pair with i, up to the nearest strictly smaller value on the left.
        // right[i]: ends that can pair with i, up to the nearest smaller-or-equal value on the right.
        vector<long long> left(n), right(n);
        vector<int> stack;
        for (int i = 0; i < n; i++) {
            while (!stack.empty() && arr[stack.back()] >= arr[i]) stack.pop_back();
            left[i] = i - (stack.empty() ? -1 : stack.back());
            stack.push_back(i);
        }
        stack.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!stack.empty() && arr[stack.back()] > arr[i]) stack.pop_back();
            right[i] = (stack.empty() ? n : stack.back()) - i;
            stack.push_back(i);
        }
        long long total = 0;
        for (int i = 0; i < n; i++) {
            total = (total + (arr[i] * left[i]) % MOD * right[i]) % MOD;
        }
        return (int)total;
    }
};
