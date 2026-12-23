#include <regex>
#include <string>
using namespace std;

class Solution {
public:
    string decodeString(string s) {
        regex group("([0-9]+)\\[([a-z]*)\\]");  // a count, then brackets with only letters inside
        while (s.find('[') != string::npos) {
            string expanded;
            size_t done = 0;
            for (sregex_iterator it(s.begin(), s.end(), group), none; it != none; ++it) {
                smatch found = *it;
                size_t start = found.position(), end = start + found.length();
                int times = stoi(found[1].str());
                string text = found[2].str(), copies;
                for (int i = 0; i < times; i++) copies += text;
                expanded += s.substr(done, start - done) + copies;
                done = end;
            }
            s = expanded + s.substr(done);
        }
        return s;
    }
};
