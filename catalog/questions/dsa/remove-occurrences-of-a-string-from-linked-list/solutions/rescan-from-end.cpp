#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    ListNode* removeOccurrences(ListNode* head, vector<int>& pattern) {
        vector<int> letters;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            letters.push_back(node->val);
        }
        int k = pattern.size();
        while (true) {
            int found = -1;
            for (int i = (int)letters.size() - k; i >= 0; i--) {
                if (equal(pattern.begin(), pattern.end(), letters.begin() + i)) {
                    found = i;
                    break;
                }
            }
            if (found < 0) break;
            letters.erase(letters.begin() + found, letters.begin() + found + k);
        }
        ListNode* result = nullptr;
        for (int i = (int)letters.size() - 1; i >= 0; i--) {
            result = new ListNode(letters[i], result);
        }
        return result;
    }
};
