#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> diStringMatch(string s) {
        int lo = 0, hi = s.size();
        vector<int> perm;
        perm.reserve(s.size() + 1);
        for (char ch : s) {
            if (ch == 'I') perm.push_back(lo++);
            else perm.push_back(hi--);
        }
        perm.push_back(lo);
        return perm;
    }
};
