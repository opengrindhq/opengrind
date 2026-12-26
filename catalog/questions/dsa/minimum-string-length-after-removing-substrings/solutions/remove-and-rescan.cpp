#include <string>
using namespace std;

class Solution {
public:
    int minLength(string s) {
        while (true) {
            if (s.find("AB") != string::npos) {
                s.erase(s.find("AB"), 2);
            } else if (s.find("CD") != string::npos) {
                s.erase(s.find("CD"), 2);
            } else {
                return (int)s.size();
            }
        }
    }
};
