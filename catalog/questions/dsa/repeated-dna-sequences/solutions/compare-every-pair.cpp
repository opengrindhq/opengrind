#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findRepeatedDnaSequences(string s) {
        vector<string> windows;
        for (int i = 0; i + 10 <= (int)s.size(); i++) {
            windows.push_back(s.substr(i, 10));
        }
        vector<string> out;
        for (int i = 0; i < (int)windows.size(); i++) {
            for (int j = i + 1; j < (int)windows.size(); j++) {
                if (windows[i] == windows[j] && find(out.begin(), out.end(), windows[i]) == out.end()) {
                    out.push_back(windows[i]);
                }
            }
        }
        return out;
    }
};
