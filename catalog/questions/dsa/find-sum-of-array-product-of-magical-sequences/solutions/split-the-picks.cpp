#include <vector>
using namespace std;

class Solution {
    static const long long MOD = 1000000007LL;
    int m, k, n;
    vector<int> nums, counts, carried, written;  // counts: how many picks each position gets
    vector<long long> fact;
    long long result;

    void weigh() {
        long long orders = fact[m], product = 1;
        int ones = 0, carry = 0;
        for (int position = 0; position < n; position++) {
            int c = counts[position];
            orders /= fact[c];
            for (int i = 0; i < c; i++) product = product * nums[position] % MOD;
            carried[position] = carry;
            int total = carry + c;
            written[position] = total & 1;
            ones += total & 1;
            carry = total >> 1;
        }
        ones += __builtin_popcount(carry);  // the carry past the last position is part of the sum too
        long long worth = ones == k ? orders % MOD * product % MOD : 0;
        result = (result + worth) % MOD;
    }

    void split(int position, int left) {
        if (position == n - 1) {
            counts[position] = left;
            weigh();
            return;
        }
        for (int c = left; c >= 0; c--) {
            counts[position] = c;
            split(position + 1, left - c);
        }
    }

public:
    int magicalProductSum(int m, int k, vector<int>& nums) {
        this->m = m;
        this->k = k;
        this->nums = nums;
        n = (int)nums.size();
        fact.assign(m + 1, 1);
        for (int i = 1; i <= m; i++) fact[i] = fact[i - 1] * i;  // 20! still fits in 64 bits
        counts.assign(n, 0);
        carried.assign(n, 0);
        written.assign(n, 0);
        result = 0;
        split(0, m);
        return (int)result;
    }
};
