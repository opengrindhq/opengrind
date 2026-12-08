#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string sortString(string s) {
        vector<int> counts(26, 0);
        for (char ch : s) counts[ch - 'a']++;
        string out;
        out.reserve(s.size());
        for (int i = 0; i < 26; i++) out.append(counts[i], (char)('a' + i));
        return out;
    }
};
