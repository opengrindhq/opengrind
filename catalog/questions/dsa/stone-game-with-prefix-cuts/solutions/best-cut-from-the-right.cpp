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
        long long best = prefix[n - 1];
        for (int i = n - 2; i >= 1; i--) {
            best = max(best, prefix[i] - best);
        }
        return best;
    }
};
