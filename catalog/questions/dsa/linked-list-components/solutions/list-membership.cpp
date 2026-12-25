#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numComponents(ListNode* head, vector<int>& nums) {
        int components = 0;
        bool inRun = false;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            if (find(nums.begin(), nums.end(), node->val) != nums.end()) {
                if (!inRun) components++;
                inRun = true;
            } else {
                inRun = false;
            }
        }
        return components;
    }
};
