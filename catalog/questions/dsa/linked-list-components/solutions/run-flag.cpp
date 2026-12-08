#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int numComponents(ListNode* head, vector<int>& nums) {
        unordered_set<int> wanted(nums.begin(), nums.end());
        int components = 0;
        bool inRun = false;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            if (wanted.count(node->val)) {
                if (!inRun) components++;
                inRun = true;
            } else {
                inRun = false;
            }
        }
        return components;
    }
};
