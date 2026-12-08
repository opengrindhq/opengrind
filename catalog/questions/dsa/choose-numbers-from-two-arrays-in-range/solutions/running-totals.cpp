#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int countBalancedWays(vector<int>& nums1, vector<int>& nums2) {
        const long long MOD = 1000000007LL;
        map<int, long long> ways;
        long long total = 0;
        for (size_t i = 0; i < nums1.size(); i++) {
            int a = nums1[i], c = nums2[i];
            map<int, long long> nxt;
            for (const auto& entry : ways) {
                int b = entry.first;
                long long w = entry.second;
                nxt[b + a] = (nxt[b + a] + w) % MOD;
                nxt[b - c] = (nxt[b - c] + w) % MOD;
            }
            nxt[a] = (nxt[a] + 1) % MOD;
            nxt[-c] = (nxt[-c] + 1) % MOD;
            ways = nxt;
            total = (total + ways[0]) % MOD;
        }
        return (int)total;
    }
};
