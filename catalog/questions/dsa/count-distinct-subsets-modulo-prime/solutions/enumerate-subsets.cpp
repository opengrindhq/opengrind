class Solution {
public:
    int countDistinctSubsets(vector<int>& arr) {
        const long long MOD = 1000000007LL;
        // Only short lists can finish, so 62 bits are plenty.
        int n = min((int)arr.size(), 62);
        long long choices = 1LL << n;
        long long count = 0;
        for (long long mask = 0; mask < choices; mask++) {
            // Each bit of mask says whether that position is in the choice.
            vector<int> chosen;
            for (int i = 0; i < n; i++)
                if (mask >> i & 1) chosen.push_back(i);
            vector<int> values;
            for (int i : chosen) values.push_back(arr[i]);
            unordered_set<int> different(values.begin(), values.end());
            if (different.size() == values.size()) count++;
        }
        return (int)(count % MOD);
    }
};
