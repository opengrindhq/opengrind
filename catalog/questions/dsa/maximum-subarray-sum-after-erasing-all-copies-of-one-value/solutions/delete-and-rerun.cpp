#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    long long bestRun(const vector<int>& values) {
        long long best = values[0], current = values[0];
        for (size_t i = 1; i < values.size(); i++) {
            long long v = values[i];
            current = max(current + v, v);
            best = max(best, current);
        }
        return best;
    }

public:
    long long maxSubarraySum(vector<int>& nums) {
        long long answer = bestRun(nums);
        unordered_set<int> choices(nums.begin(), nums.end());
        for (int x : choices) {
            vector<int> rest;
            for (int v : nums) {
                if (v != x) rest.push_back(v);
            }
            if (!rest.empty()) {
                long long candidate = bestRun(rest);
                answer = max(answer, candidate);
            }
        }
        return answer;
    }
};
