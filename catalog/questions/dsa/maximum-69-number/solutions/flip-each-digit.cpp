#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maximum69Number(int num) {
        string s = to_string(num);
        int best = num;
        for (size_t i = 0; i < s.size(); i++) {
            char flipped = s[i] == '9' ? '6' : '9';
            string candidate = s;
            candidate[i] = flipped;
            best = max(best, stoi(candidate));
        }
        return best;
    }
};
