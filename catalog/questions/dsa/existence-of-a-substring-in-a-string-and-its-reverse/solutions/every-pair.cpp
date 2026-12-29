#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSubstringPresent(string s) {
        string backward(s.rbegin(), s.rend());
        vector<string> pieces, others;
        for (size_t i = 0; i + 1 < s.size(); i++) {
            pieces.push_back(s.substr(i, 2));
            others.push_back(backward.substr(i, 2));
        }
        for (size_t i = 0; i < pieces.size(); i++) {
            for (size_t j = 0; j < others.size(); j++) {
                if (pieces[i] == others[j]) return true;
            }
        }
        return false;
    }
};
