#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minOperations(vector<int>& nums, vector<int>& queries) {
        vector<long long> values(nums.begin(), nums.end());
        sort(values.begin(), values.end());
        int n = (int)values.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + values[i];
        long long total = prefix[n];
        vector<long long> answers;
        answers.reserve(queries.size());
        for (int q : queries) {
            long long target = q;
            int k = (int)(upper_bound(values.begin(), values.end(), target) - values.begin());
            long long below = target * k - prefix[k];
            long long above = (total - prefix[k]) - target * (n - k);
            answers.push_back(below + above);
        }
        return answers;
    }
};
