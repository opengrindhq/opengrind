#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mismatches(string s1, string s2) {
        vector<int> diffs;
        for (int i = 0; i < (int)s1.size(); i++) {
            if (s1[i] != s2[i]) diffs.push_back(i);
        }
        if (diffs.empty()) diffs.push_back(-1);
        return diffs;
    }
};
