#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findRepeatedDnaSequences(string s) {
        const int mask = (1 << 20) - 1;
        unordered_set<int> seen;
        unordered_map<int, string> repeated;
        int code = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            int bits = s[i] == 'A' ? 0 : s[i] == 'C' ? 1 : s[i] == 'G' ? 2 : 3;
            code = ((code << 2) | bits) & mask;
            if (i >= 9) {
                int start = i - 9;
                if (seen.count(code) && !repeated.count(code)) {
                    repeated[code] = s.substr(start, 10);
                }
                seen.insert(code);
            }
        }
        vector<string> out;
        for (auto& kv : repeated) {
            out.push_back(kv.second);
        }
        return out;
    }
};
