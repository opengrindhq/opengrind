#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> ambiguousCoordinates(string s) {
        string digits = s.substr(1, s.size() - 2);
        vector<string> answers;
        for (size_t cut = 1; cut < digits.size(); cut++) {
            string xPart = digits.substr(0, cut);
            string yPart = digits.substr(cut);
            vector<string> xs = readings(xPart);
            vector<string> ys = readings(yPart);
            for (const string& x : xs) {
                for (const string& y : ys) {
                    answers.push_back("(" + x + ", " + y + ")");
                }
            }
        }
        return answers;
    }

private:
    vector<string> readings(const string& part) {
        vector<string> found;
        string reading = part;
        bool frontOk = part == "0" || part[0] != '0';
        bool allowed = frontOk;  // with no point, only the front matters
        if (allowed) {
            found.push_back(reading);
        }
        for (size_t point = 1; point < part.size(); point++) {
            string whole = part.substr(0, point);
            string frac = part.substr(point);
            reading = whole + "." + frac;
            frontOk = whole == "0" || whole[0] != '0';
            bool endOk = frac.back() != '0';
            allowed = frontOk && endOk;
            if (allowed) {
                found.push_back(reading);
            }
        }
        return found;
    }
};
