#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> ambiguousCoordinates(string s) {
        string digits = s.substr(1, s.size() - 2);
        vector<string> answers;
        for (size_t cut = 1; cut < digits.size(); cut++) {
            for (const string& x : readings(digits.substr(0, cut))) {
                for (const string& y : readings(digits.substr(cut))) {
                    answers.push_back("(" + x + ", " + y + ")");
                }
            }
        }
        return answers;
    }

private:
    vector<string> readings(const string& part) {
        vector<string> found;
        if (part == "0" || part[0] != '0') {
            found.push_back(part);
        }
        for (size_t cut = 1; cut < part.size(); cut++) {
            string whole = part.substr(0, cut);
            string frac = part.substr(cut);
            if ((whole == "0" || whole[0] != '0') && frac.back() != '0') {
                found.push_back(whole + "." + frac);
            }
        }
        return found;
    }
};
