#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int mostFrequent(vector<int>& nums, int key) {
        unordered_map<int, int> counts;
        for (size_t i = 0; i + 1 < nums.size(); i++) {  // the last number has nothing after it
            int number = nums[i], follower = nums[i + 1];
            if (number == key) {
                int times = counts[follower] + 1;
                counts[follower] = times;
            }
        }
        int best = -1, most = 0;
        for (const auto& [value, count] : counts) {
            if (count > most) {
                best = value;
                most = count;
            }
        }
        return best;
    }
};
