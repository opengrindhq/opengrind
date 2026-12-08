#include <algorithm>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool isSubstringPresent(string s) {
        unordered_set<string> pairs;
        for (size_t i = 0; i + 1 < s.size(); i++) pairs.insert(s.substr(i, 2));
        string reversed(s.rbegin(), s.rend());
        for (size_t i = 0; i + 1 < reversed.size(); i++) {
            if (pairs.count(reversed.substr(i, 2))) return true;
        }
        return false;
    }
};
