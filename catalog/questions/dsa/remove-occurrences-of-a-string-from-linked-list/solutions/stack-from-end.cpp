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
        vector<int> kept;
        for (int i = (int)letters.size() - 1; i >= 0; i--) {
            int letter = letters[i];
            kept.push_back(letter);
            // The newest k letters (or all, if fewer), newest first, so they read in list order.
            int start = max(0, (int)kept.size() - k);
            vector<int> top(kept.begin() + start, kept.end());
            reverse(top.begin(), top.end());
            if (top == pattern) {
                kept.resize(start);
            }
        }
        ListNode* result = nullptr;
        for (int letter : kept) {
            result = new ListNode(letter, result);
        }
        return result;
    }
};
