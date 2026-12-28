#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canTransform(string& source, string& target) {
        if (source.size() != target.size()) return false;
        vector<int> needed(26, -1);
        for (size_t i = 0; i < source.size(); i++) {
            int a = source[i] - 'a', b = target[i] - 'a';
            if (needed[a] == -1) needed[a] = b;
            else if (needed[a] != b) return false;
        }
        if (source == target) return true;
        vector<bool> used(26, false);
        int distinct = 0;
        for (char c : target) {
            if (!used[c - 'a']) {
                used[c - 'a'] = true;
                distinct++;
            }
        }
        int spare = 26 - distinct;
        return spare > 0;
    }
};
