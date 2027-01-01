#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumRemovals(string s, string p, vector<int>& removable) {
        for (int k = (int)removable.size(); k >= 0; k--) {
            vector<char> gone(s.size(), 0);
            for (int i = 0; i < k; i++) gone[removable[i]] = 1;
            size_t j = 0;
            for (size_t idx = 0; idx < s.size() && j < p.size(); idx++) {
                if (!gone[idx] && s[idx] == p[j]) j++;
            }
            if (j == p.size()) return k;
        }
        return 0;
    }
};
