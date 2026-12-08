#include <string>
using namespace std;

class Solution {
public:
    string validateEmail(string email) {
        size_t at = email.find('@');
        if (at == string::npos || email.find('@', at + 1) != string::npos) return "Rejected";
        if (at == 0 || at == email.size() - 1) return "Rejected";
        size_t dot = email.rfind('.');
        if (dot == string::npos || dot < at) return "Rejected";
        if (email.size() - dot - 1 < 2) return "Rejected";
        return "Accepted";
    }
};
