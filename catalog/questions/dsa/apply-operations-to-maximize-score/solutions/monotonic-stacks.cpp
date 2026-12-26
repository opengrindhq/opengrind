#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumScore(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        int n = nums.size();
        int top = *max_element(nums.begin(), nums.end());
        vector<int> omega(top + 1, 0);
        for (int p = 2; p <= top; p++)
            if (omega[p] == 0)
                for (int m = p; m <= top; m += p) omega[m]++;

        vector<int> score(n), left(n), right(n);
        for (int i = 0; i < n; i++) score[i] = omega[nums[i]];

        vector<int> st;
        for (int i = 0; i < n; i++) {
            while (!st.empty() && score[st.back()] < score[i]) st.pop_back();
            int before = st.empty() ? -1 : st.back();
            left[i] = before;
            st.push_back(i);
        }
        st.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!st.empty() && score[st.back()] <= score[i]) st.pop_back();
            int after = st.empty() ? n : st.back();
            right[i] = after;
            st.push_back(i);
        }

        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return nums[a] > nums[b]; });

        long long result = 1;
        long long remaining = k;
        for (int i : order) {
            if (remaining == 0) break;
            long long blocks = (long long)(i - left[i]) * (right[i] - i);
            long long take = min(remaining, blocks);
            result = result * powmod(nums[i], take, MOD) % MOD;
            remaining -= take;
        }
        return (int)result;
    }

private:
    long long powmod(long long base, long long exp, long long mod) {
        long long r = 1;
        base %= mod;
        while (exp > 0) {
            if (exp & 1) r = r * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return r;
    }
};
