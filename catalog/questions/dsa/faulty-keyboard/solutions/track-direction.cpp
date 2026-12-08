#include <algorithm>
#include <deque>
#include <string>
using namespace std;

class Solution {
public:
    string finalString(string s) {
        deque<char> text;
        bool flipped = false;
        for (char c : s) {
            if (c == 'i') {
                flipped = !flipped;
            } else if (flipped) {
                text.push_front(c);
            } else {
                text.push_back(c);
            }
        }
        string out(text.begin(), text.end());
        if (flipped) {
            reverse(out.begin(), out.end());
        }
        return out;
    }
};
