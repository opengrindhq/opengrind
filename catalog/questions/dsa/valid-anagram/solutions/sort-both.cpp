#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    bool isAnagram(string s, string t) {
        if (s.size() != t.size()) {
            return false; // different lengths can't hold the same letters
        }
        string sorted_s = s;
        string sorted_t = t;
        sort(sorted_s.begin(), sorted_s.end());
        sort(sorted_t.begin(), sorted_t.end());
        for (size_t i = 0; i < sorted_s.size(); i++) {
            if (sorted_s[i] != sorted_t[i]) {
                return false;
            }
        }
        return true;
    }
};
