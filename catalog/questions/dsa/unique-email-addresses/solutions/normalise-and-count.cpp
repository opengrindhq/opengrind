#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int numUniqueEmails(vector<string>& emails) {
        unordered_set<string> seen;
        for (const string& email : emails) {
            size_t at = email.find('@');
            string name;
            for (size_t i = 0; i < at; i++) {
                char c = email[i];
                if (c == '+') break;  // the first plus ends the name
                if (c != '.') name += c;
            }
            string mailbox = name + email.substr(at);  // the domain keeps its dots
            seen.insert(mailbox);  // a mailbox already in the set changes nothing
        }
        return (int)seen.size();
    }
};
