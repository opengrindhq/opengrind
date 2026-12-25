class Solution {
public:
    int countDistinctSubsets(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        unordered_map<int, long long> counts;
        for (int x : arr) counts[x]++;
        long long ways = 1;
        for (auto& entry : counts) {
            long long options = entry.second + 1;
            ways = ways * options % MOD;
        }
        return (int)ways;
    }
};
