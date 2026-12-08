#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextGreaterFrequency(vector<int>& nums) {
        unordered_map<int, int> freq;
        for (int x : nums) freq[x]++;
        int n = nums.size();
        vector<int> result(n, -1);
        vector<int> stack;
        for (int i = n - 1; i >= 0; i--) {
            int count = freq[nums[i]];
            while (!stack.empty() && freq[nums[stack.back()]] <= count) stack.pop_back();
            if (!stack.empty()) result[i] = nums[stack.back()];
            stack.push_back(i);
        }
        return result;
    }
};
