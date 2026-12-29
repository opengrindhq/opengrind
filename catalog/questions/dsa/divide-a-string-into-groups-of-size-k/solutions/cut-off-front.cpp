#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> divideString(string s, int k, char fill) {
        vector<string> groups;
        string rest = s;
        while (!rest.empty()) {
            string group = rest.substr(0, k);
            // Everything after the group is copied into a new string.
            rest = rest.substr(group.size());
            int missing = k - (int)group.size();
            group.append(missing, fill);
            groups.push_back(group);
        }
        return groups;
    }
};
