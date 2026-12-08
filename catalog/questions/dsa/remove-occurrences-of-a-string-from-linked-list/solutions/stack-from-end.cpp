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
            kept.push_back(letters[i]);
            int n = kept.size();
            if (n >= k) {
                bool match = true;
                for (int j = 0; j < k && match; j++) {
                    if (kept[n - 1 - j] != pattern[j]) match = false;
                }
                if (match) kept.resize(n - k);
            }
        }
        ListNode* result = nullptr;
        for (int c : kept) {
            result = new ListNode(c, result);
        }
        return result;
    }
};
