#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int prefixCount(vector<string>& words, string pref) {
        int m = pref.size();
        int count = 0;
        for (int i = 0; i < (int)words.size(); i++) {
            const string& w = words[i];
            // A word shorter than pref gives all its letters, which can never equal pref.
            string lead = w.substr(0, m);
            if (lead == pref) count++;
        }
        return count;
    }
};
