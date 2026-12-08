#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> divideString(string s, int k, char fill) {
        int pad = (k - (int)s.size() % k) % k;
        s.append(pad, fill);
        vector<string> groups;
        for (int i = 0; i < (int)s.size(); i += k) {
            groups.push_back(s.substr(i, k));
        }
        return groups;
    }
};
