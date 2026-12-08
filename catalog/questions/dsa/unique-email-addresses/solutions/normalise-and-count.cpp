#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numUniqueEmails(vector<string>& emails) {
        set<string> seen;
        for (const string& email : emails) {
            size_t at = email.find('@');
            string kept;
            for (size_t i = 0; i < at; i++) {
                char c = email[i];
                if (c == '+') break;
                if (c != '.') kept += c;
            }
            seen.insert(kept + email.substr(at));
        }
        return (int)seen.size();
    }
};
