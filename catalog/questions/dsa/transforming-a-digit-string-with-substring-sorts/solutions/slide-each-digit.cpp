#include <string>
using namespace std;

class Solution {
public:
    bool isTransformable(string s, string t) {
        string row = s;
        for (int i = 0; i < (int)t.size(); i++) {
            char digit = t[i];
            int j = i;
            while (j < (int)row.size() && row[j] > digit) j++;
            if (j == (int)row.size() || row[j] != digit) return false;
            row.erase(j, 1);
            row.insert(i, 1, digit);
        }
        return true;
    }
};
