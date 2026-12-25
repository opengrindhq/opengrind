#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countSegments(string s) {
        vector<string> parts(1);
        for (char ch : s) {
            if (ch == ' ') {
                parts.push_back("");
            } else {
                parts.back() += ch;
            }
        }
        int count = 0;
        for (const string& part : parts) {
            if (part != "") {  // spaces side by side or at an end leave empty parts
                count++;
            }
        }
        return count;
    }
};
