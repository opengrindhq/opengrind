#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextGreaterElement(vector<int>& nums1, vector<int>& nums2) {
        vector<int> answer;
        for (int value : nums1) {
            int place = find(nums2.begin(), nums2.end(), value) - nums2.begin();
            int found = -1;
            for (int j = place + 1; j < (int)nums2.size(); j++) {
                if (nums2[j] > value) {
                    found = nums2[j];
                    break;
                }
            }
            answer.push_back(found);
        }
        return answer;
    }
};
