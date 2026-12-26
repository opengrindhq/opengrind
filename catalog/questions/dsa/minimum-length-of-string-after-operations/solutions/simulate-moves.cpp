#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumLength(string s) {
        string chars = s;
        bool changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i < (int)chars.size(); i++) {
                char c = chars[i];
                vector<int> left, right;
                for (int j = 0; j < i; j++) {
                    if (chars[j] == c) left.push_back(j);
                }
                for (int j = i + 1; j < (int)chars.size(); j++) {
                    if (chars[j] == c) right.push_back(j);
                }
                if (!left.empty() && !right.empty()) {
                    int a = left.back(), b = right.front();
                    // Delete the right copy first, so the left index is still valid.
                    chars.erase(b, 1);
                    chars.erase(a, 1);
                    changed = true;
                    break;
                }
            }
        }
        return chars.size();
    }
};
