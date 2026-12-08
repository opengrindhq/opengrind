#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> gcdValues(vector<int>& nums, vector<long long>& queries) {
        int top = *max_element(nums.begin(), nums.end());
        vector<long long> count(top + 1, 0), exact(top + 1, 0), running(top + 1, 0);
        for (int x : nums) count[x]++;
        for (int g = top; g >= 1; g--) {
            long long together = 0;
            for (int m = g; m <= top; m += g) together += count[m];
            exact[g] = together * (together - 1) / 2;
            for (int m = 2 * g; m <= top; m += g) exact[g] -= exact[m];
        }
        for (int g = 1; g <= top; g++) running[g] = running[g - 1] + exact[g];
        vector<int> answer;
        answer.reserve(queries.size());
        for (long long q : queries) {
            answer.push_back((int)(upper_bound(running.begin(), running.end(), q) - running.begin()));
        }
        return answer;
    }
};
