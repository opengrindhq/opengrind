#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextGreaterFrequency(vector<int>& nums) {
        unordered_map<int, int> freq;
        for (int x : nums) freq[x]++;
        vector<int> counts;  // how often the value at each position appears
        for (int x : nums) counts.push_back(freq[x]);
        int n = nums.size();
        vector<int> result(n, -1);
        vector<int> stack;  // positions that can still be an answer, the nearest on top
        for (int i = n - 1; i >= 0; i--) {
            // Position i is nearer to everyone on the left, and at least as high.
            while (!stack.empty() && counts[stack.back()] <= counts[i]) stack.pop_back();
            if (!stack.empty()) {
                int j = stack.back();
                result[i] = nums[j];
            }
            stack.push_back(i);
        }
        return result;
    }
};
