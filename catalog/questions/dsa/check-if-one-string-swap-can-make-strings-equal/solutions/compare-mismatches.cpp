#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool areAlmostEqual(string s1, string s2) {
        vector<int> diff;
        for (int i = 0; i < (int)s1.size(); i++) {
            if (s1[i] != s2[i]) {
                if (diff.size() == 2) return false;
                diff.push_back(i);
            }
        }
        if (diff.empty()) return true;
        if (diff.size() == 1) return false;
        int first = diff[0], second = diff[1];
        return s1[first] == s2[second] && s1[second] == s2[first];
    }
};
