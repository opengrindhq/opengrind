#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countBalancedWays(vector<int>& nums1, vector<int>& nums2) {
        const long long MOD = 1000000007LL;
        unordered_map<int, long long> ways;  // difference -> how many splits ending at the last index have it
        long long total = 0;
        for (size_t i = 0; i < nums1.size(); i++) {
            int a = nums1[i], c = nums2[i];
            unordered_map<int, long long> nxt;
            // A new range starts here: take a alone, or c alone.
            nxt[a] += 1;
            nxt[-c] += 1;
            // Every split that ended one index earlier goes on, both ways.
            for (const auto& entry : ways) {
                int diff = entry.first;
                long long count = entry.second;
                int up = diff + a, down = diff - c;
                nxt[up] = (nxt[up] + count) % MOD;
                nxt[down] = (nxt[down] + count) % MOD;
            }
            ways = nxt;
            long long good = ways.count(0) ? ways[0] : 0;
            total = (total + good) % MOD;
        }
        return (int)total;
    }
};
