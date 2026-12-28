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
        vector<int> result;
        for (int i = 0; i < n; i++) {
            int answer = -1;
            for (int j = i + 1; j < n; j++) {
                if (counts[j] > counts[i]) {
                    answer = nums[j];
                    break;
                }
            }
            result.push_back(answer);
        }
        return result;
    }
};
