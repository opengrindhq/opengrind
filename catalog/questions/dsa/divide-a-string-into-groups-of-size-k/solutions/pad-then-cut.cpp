#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> divideString(string s, int k, char fill) {
        int leftover = (int)s.size() % k;
        // The outer % k turns a whole extra group of k into 0.
        int pad = (k - leftover) % k;
        string padded = s + string(pad, fill);
        vector<string> groups;
        for (int i = 0; i < (int)padded.size(); i += k) {
            string group = padded.substr(i, k);
            groups.push_back(group);
        }
        return groups;
    }
};
