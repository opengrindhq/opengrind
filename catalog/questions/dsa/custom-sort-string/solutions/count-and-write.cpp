#include <string>
using namespace std;

class Solution {
public:
    string customSortString(string order, string s) {
        int counts[26] = {0};
        bool inOrder[26] = {false};
        for (char c : order) inOrder[c - 'a'] = true;
        for (char c : s) counts[c - 'a']++;
        string out;
        for (char c : order) out.append(counts[c - 'a'], c);
        for (char c : s) {
            if (!inOrder[c - 'a']) out += c;
        }
        return out;
    }
};
