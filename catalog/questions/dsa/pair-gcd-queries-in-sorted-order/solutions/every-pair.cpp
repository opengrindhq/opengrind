#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> gcdValues(vector<int>& nums, vector<long long>& queries) {
        vector<int> ordered;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int g = gcd(nums[i], nums[j]);
                ordered.push_back(g);
            }
        }
        sort(ordered.begin(), ordered.end());
        vector<int> answer;
        answer.reserve(queries.size());
        for (long long q : queries) answer.push_back(ordered[q]);
        return answer;
    }
};
