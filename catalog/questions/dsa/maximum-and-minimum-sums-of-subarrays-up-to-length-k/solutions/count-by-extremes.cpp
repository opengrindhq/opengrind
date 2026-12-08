#include <vector>
using namespace std;

class Solution {
public:
    long long minMaxSubarraySum(vector<int>& nums, int k) {
        int n = nums.size();
        long long K = k - 1;
        // Pairs (x, y) with x, y >= 0 and x + y <= m.
        auto tri = [](long long m) -> long long { return m >= 0 ? (m + 1) * (m + 2) / 2 : 0; };
        long long total = 0;
        for (int pass = 0; pass < 2; pass++) {
            bool isMax = (pass == 0);
            vector<int> L(n, -1), R(n, n), st;
            for (int i = 0; i < n; i++) {
                while (!st.empty() && (isMax ? nums[st.back()] < nums[i] : nums[st.back()] > nums[i])) st.pop_back();
                L[i] = st.empty() ? -1 : st.back();
                st.push_back(i);
            }
            st.clear();
            for (int i = n - 1; i >= 0; i--) {
                while (!st.empty() && (isMax ? nums[st.back()] <= nums[i] : nums[st.back()] >= nums[i])) st.pop_back();
                R[i] = st.empty() ? n : st.back();
                st.push_back(i);
            }
            for (int i = 0; i < n; i++) {
                long long A = i - L[i], B = R[i] - i;
                long long cnt = tri(K) - tri(K - A) - tri(K - B) + tri(K - A - B);
                total += (long long)nums[i] * cnt;
            }
        }
        return total;
    }
};
