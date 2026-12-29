#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool isSubstringPresent(string s) {
        unordered_set<string> pieces;
        for (size_t i = 0; i + 1 < s.size(); i++) {
            string piece = s.substr(i, 2);
            pieces.insert(piece);
        }
        string backward(s.rbegin(), s.rend());
        for (size_t j = 0; j + 1 < backward.size(); j++) {
            string other = backward.substr(j, 2);
            if (pieces.count(other)) return true;
        }
        return false;
    }
};
