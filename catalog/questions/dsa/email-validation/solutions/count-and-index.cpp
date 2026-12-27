#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string validateEmail(string email) {
        int n = static_cast<int>(email.size());
        int ats = static_cast<int>(count(email.begin(), email.end(), '@'));
        if (ats != 1) return "Rejected";
        int at = static_cast<int>(email.find('@'));
        if (at == 0 || at == n - 1) return "Rejected";
        size_t found = email.rfind('.');
        int dot = found == string::npos ? -1 : static_cast<int>(found);  // the final dot, or -1 when there is none
        if (dot < at) return "Rejected";  // every other dot is even earlier
        int after = n - dot - 1;
        if (after < 2) return "Rejected";
        return "Accepted";
    }
};
