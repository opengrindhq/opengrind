#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextGreaterElement(vector<int>& nums1, vector<int>& nums2) {
        vector<int> answer;
        unordered_map<int, int> nextGreater;
        vector<int> waiting;  // values still looking for a larger one, largest at the bottom
        for (int value : nums2) {
            while (!waiting.empty() && waiting.back() < value) {
                int smaller = waiting.back();
                waiting.pop_back();
                nextGreater[smaller] = value;
            }
            waiting.push_back(value);
        }
        for (int asked : nums1) {
            auto entry = nextGreater.find(asked);
            int found = entry == nextGreater.end() ? -1 : entry->second;
            answer.push_back(found);
        }
        return answer;
    }
};
