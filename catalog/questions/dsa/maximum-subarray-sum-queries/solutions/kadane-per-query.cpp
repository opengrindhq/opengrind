#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> maxSubarrayQueries(vector<int>& arr, vector<vector<int>>& queries) {
        vector<long long> answers;
        for (auto& q : queries) {
            int l = q[0], r = q[1];
            long long cur = arr[l], best = arr[l];
            for (int i = l + 1; i <= r; i++) {
                cur = max((long long)arr[i], cur + arr[i]);
                best = max(best, cur);
            }
            answers.push_back(best);
        }
        return answers;
    }
};
