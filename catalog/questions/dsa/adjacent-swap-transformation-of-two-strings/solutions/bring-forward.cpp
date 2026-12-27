#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> adjacentSwapPath(string source, string target) {
        string x = source, y = target;
        sort(x.begin(), x.end());
        sort(y.begin(), y.end());
        vector<string> states;
        if (x != y) return states;
        string s = source;
        states.push_back(s);
        for (int i = 0; i < (int)target.size(); i++) {
            char ch = target[i];
            int found = i;
            while (s[found] != ch) found++;
            int j = found;
            while (j > i) {
                swap(s[j - 1], s[j]);
                j--;
                states.push_back(s);
            }
        }
        return states;
    }
};
