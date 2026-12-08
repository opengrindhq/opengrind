#include <string>
using namespace std;

class Solution {
public:
    int minLength(string s) {
        string kept;
        for (char ch : s) {
            size_t n = kept.size();
            if (n > 0 && ((kept[n - 1] == 'A' && ch == 'B') || (kept[n - 1] == 'C' && ch == 'D'))) {
                kept.pop_back();
            } else {
                kept.push_back(ch);
            }
        }
        return (int)kept.size();
    }
};
