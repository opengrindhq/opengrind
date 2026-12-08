#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string restoreString(string s, vector<int>& indices) {
        string out(s.size(), ' ');
        for (size_t i = 0; i < s.size(); i++) {
            out[indices[i]] = s[i];
        }
        return out;
    }
};
