#include <string>
using namespace std;

class Solution {
public:
    string removeOccurrences(string s, string part) {
        while (s.find(part) != string::npos) {
            size_t i = s.find(part);
            size_t end = i + part.size();
            s = s.substr(0, i) + s.substr(end);
        }
        return s;
    }
};
