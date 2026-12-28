class Solution {
public:
    long long scoreDifference(vector<int>& stones) {
        int n = stones.size();
        vector<long long> prefix(n);
        long long total = 0;
        for (int i = 0; i < n; i++) {
            total += stones[i];
            prefix[i] = total;
        }
        long long best = prefix[n - 1]; // take everything: the other player has no move left
        for (int k = n - 2; k >= 1; k--) {
            long long theirs = best; // cut at k, and the best of the later cuts is the other player's
            long long worth = prefix[k] - theirs;
            best = max(best, worth);
        }
        return best;
    }
};
