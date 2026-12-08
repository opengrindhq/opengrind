#include <string>
using namespace std;

class Solution {
public:
    bool hasMatch(string s, string p) {
        size_t star = p.find('*');
        string head = p.substr(0, star);
        string tail = p.substr(star + 1);
        size_t start = s.find(head);
        if (start == string::npos) {
            return false;
        }
        return s.find(tail, start + head.size()) != string::npos;
    }
};
