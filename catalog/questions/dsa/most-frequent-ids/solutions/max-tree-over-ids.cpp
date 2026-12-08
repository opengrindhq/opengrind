#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> mostFrequentIDs(vector<int>& nums, vector<int>& freq) {
        const int size = 1 << 17;
        vector<long long> best(2 * size, 0);
        vector<long long> count(size, 0);
        vector<long long> answer;
        answer.reserve(nums.size());
        for (size_t i = 0; i < nums.size(); i++) {
            int x = nums[i];
            count[x] += freq[i];
            int node = size + x;
            best[node] = count[x];
            for (node /= 2; node >= 1; node /= 2) {
                best[node] = max(best[2 * node], best[2 * node + 1]);
            }
            answer.push_back(best[1]);
        }
        return answer;
    }
};
