#include <cstdint>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // A whole number of any size, in 32-bit pieces, the lowest piece first. Full-size values soon pass 64 bits.
    using Big = vector<uint32_t>;
    using Entry = pair<Big, int>;

    static Big times(const Big& v, int multiplier) {
        Big grown;
        uint64_t carry = 0;
        for (uint32_t piece : v) {
            carry += (uint64_t)piece * multiplier;
            grown.push_back((uint32_t)carry);
            carry >>= 32;
        }
        if (carry > 0) grown.push_back((uint32_t)carry);
        return grown;
    }

    static int remainder(const Big& v, uint64_t mod) {
        uint64_t rest = 0;
        for (auto piece = v.rbegin(); piece != v.rend(); ++piece) rest = ((rest << 32) | *piece) % mod;
        return (int)rest;
    }

    // True when a comes after b: a larger value, or the same value at a later position.
    struct After {
        bool operator()(const Entry& a, const Entry& b) const {
            if (a.first.size() != b.first.size()) return a.first.size() > b.first.size();
            for (size_t p = a.first.size(); p-- > 0;) {
                if (a.first[p] != b.first[p]) return a.first[p] > b.first[p];
            }
            return a.second > b.second;
        }
    };

public:
    vector<int> getFinalState(vector<int>& nums, int k, int multiplier) {
        const uint64_t MOD = 1000000007ULL;
        int n = nums.size();
        vector<Big> vals(n);
        priority_queue<Entry, vector<Entry>, After> heap;
        for (int i = 0; i < n; i++) {
            vals[i] = {(uint32_t)nums[i]};
            heap.push({vals[i], i});
        }
        for (int step = 1; step <= k; step++) {
            auto [v, i] = heap.top();
            heap.pop();
            Big grown = times(v, multiplier);  // kept at full size, so the next comparison is right
            vals[i] = grown;
            heap.push({grown, i});
        }
        vector<int> result(n);
        for (int i = 0; i < n; i++) result[i] = remainder(vals[i], MOD);
        return result;
    }
};
