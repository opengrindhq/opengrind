#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> mostFrequentIDs(vector<int>& nums, vector<int>& freq) {
        unordered_map<int, long long> count;  // count[id] is how many copies of that ID there are now
        vector<long long> answer;
        for (size_t i = 0; i < nums.size(); i++) {
            int x = nums[i], f = freq[i];
            count[x] += f;
            long long largest = 0;
            for (auto& entry : count) {  // reads every count again
                largest = max(largest, entry.second);
            }
            answer.push_back(largest);
        }
        return answer;
    }
};
