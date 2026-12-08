#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextGreaterElement(vector<int>& nums1, vector<int>& nums2) {
        unordered_map<int, int> nextGreater;
        vector<int> waiting;
        for (int value : nums2) {
            while (!waiting.empty() && waiting.back() < value) {
                nextGreater[waiting.back()] = value;
                waiting.pop_back();
            }
            waiting.push_back(value);
        }
        vector<int> answer;
        for (int value : nums1) {
            auto found = nextGreater.find(value);
            answer.push_back(found == nextGreater.end() ? -1 : found->second);
        }
        return answer;
    }
};
