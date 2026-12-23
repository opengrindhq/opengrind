#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string decodeString(string s) {
        while (s.find('[') != string::npos) {
            string expanded;
            size_t done = 0, open = string::npos;
            for (size_t i = 0; i < s.size(); i++) {
                if (s[i] == '[') open = i;
                if (s[i] != ']' || open == string::npos) continue;
                // The last bracket opened is the first to close, so only letters stand between open and i.
                size_t start = open;
                while (start > done && isdigit((unsigned char)s[start - 1])) start--;
                int times = stoi(s.substr(start, open - start));
                string text = s.substr(open + 1, i - open - 1), copies;
                for (int k = 0; k < times; k++) copies += text;
                expanded += s.substr(done, start - done) + copies;
                done = i + 1;
                open = string::npos;  // the group around this one has to wait for the next pass
            }
            s = expanded + s.substr(done);
        }
        return s;
    }
};
