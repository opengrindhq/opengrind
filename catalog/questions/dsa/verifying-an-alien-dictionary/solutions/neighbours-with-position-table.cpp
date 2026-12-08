#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isAlienSorted(vector<string>& words, string order) {
        int position[26];
        for (int i = 0; i < 26; i++) {
            position[order[i] - 'a'] = i;
        }
        for (size_t w = 0; w + 1 < words.size(); w++) {
            const string& a = words[w];
            const string& b = words[w + 1];
            bool decided = false;
            for (size_t k = 0; k < min(a.size(), b.size()); k++) {
                int x = position[a[k] - 'a'], y = position[b[k] - 'a'];
                if (x != y) {
                    if (x > y) return false;
                    decided = true;
                    break;
                }
            }
            // No difference inside the shorter word: the longer one must not come first.
            if (!decided && a.size() > b.size()) return false;
        }
        return true;
    }
};
