class Solution {
public:
    int numTilings(int n) {
        const long long MOD = 1000000007LL;
        // counts[w] is how many covers a board w columns wide has. An empty board has one: no tiles.
        vector<long long> counts = {1};
        for (int width = 1; width <= n; width++) {
            // shares[left] is how many covers have their last block starting after `left` columns.
            vector<long long> shares;
            long long total = 0;
            for (int left = 0; left < width; left++) {
                int block = width - left;
                int ways = block <= 2 ? 1 : 2;
                shares.push_back(ways * counts[left]);
                total = (total + shares[left]) % MOD;
            }
            counts.push_back(total);
        }
        return (int)counts[n];
    }
};
