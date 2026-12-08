#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long largestBalancedSum(vector<int>& nums) {
        int n = nums.size();
        vector<long long> adjusted(n);
        for (int i = 0; i < n; i++) adjusted[i] = (long long)nums[i] - i;
        vector<long long> keys(adjusted);
        sort(keys.begin(), keys.end());
        keys.erase(unique(keys.begin(), keys.end()), keys.end());
        int size = keys.size();
        const long long NONE = LLONG_MIN / 4;
        vector<long long> tree(size + 1, NONE);
        long long answer = LLONG_MIN;
        for (int i = 0; i < n; i++) {
            int rank = lower_bound(keys.begin(), keys.end(), adjusted[i]) - keys.begin() + 1;
            long long before = NONE;
            for (int j = rank; j > 0; j -= j & -j) before = max(before, tree[j]);
            long long total = nums[i] + max(0LL, before);
            for (int j = rank; j <= size; j += j & -j) tree[j] = max(tree[j], total);
            answer = max(answer, total);
        }
        return answer;
    }
};
