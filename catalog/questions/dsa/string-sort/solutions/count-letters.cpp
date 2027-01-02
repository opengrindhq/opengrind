#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string sortString(string s) {
        vector<int> counts(26, 0);  // one count for each letter, a to z
        for (char ch : s) {
            int slot = ch - 'a';  // a is slot 0, z is slot 25
            counts[slot]++;
        }
        string out;
        out.reserve(s.size());
        for (int i = 0; i < 26; i++) {
            char letter = (char)('a' + i);
            for (int k = 0; k < counts[i]; k++) out.push_back(letter);
        }
        return out;
    }
};
