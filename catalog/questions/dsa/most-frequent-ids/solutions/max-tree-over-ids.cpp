#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> mostFrequentIDs(vector<int>& nums, vector<int>& freq) {
        const int size = 1 << 17;  // IDs go up to 10^5, so 2^17 boxes are enough
        // best[size + id] is that ID's count; every other place holds the larger of the two it joins
        vector<long long> best(2 * size, 0);
        vector<long long> count(size, 0);
        vector<long long> answer;
        answer.reserve(nums.size());
        for (size_t i = 0; i < nums.size(); i++) {
            int x = nums[i], f = freq[i];
            count[x] += f;
            long long copies = count[x];
            int node = size + x;
            best[node] = copies;
            for (node /= 2; node >= 1; node /= 2) {
                best[node] = max(best[2 * node], best[2 * node + 1]);
            }
            long long top = best[1];
            answer.push_back(top);
        }
        return answer;
    }
};
