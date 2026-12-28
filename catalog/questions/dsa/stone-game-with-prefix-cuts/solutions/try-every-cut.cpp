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
        // lead[last]: how far ahead the player to move finishes when stones 0..last are already one merged stone.
        vector<long long> lead(n, 0);
        for (int last = n - 2; last >= 0; last--) {
            int nearest = last + 1;
            int k = n - 1;
            long long best = prefix[k]; // take everything: the other player has no move left
            while (k > nearest) {
                k--;
                long long worth = prefix[k] - lead[k];
                best = max(best, worth);
            }
            lead[last] = best;
        }
        return lead[0];
    }
};
