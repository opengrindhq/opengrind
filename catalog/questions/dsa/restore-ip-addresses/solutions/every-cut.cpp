#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> restoreIpAddresses(string s) {
        vector<string> answers;
        int n = s.size();
        for (int first = 1; first < n; first++) {
            for (int second = first + 1; second < n; second++) {
                for (int third = second + 1; third < n; third++) {
                    vector<string> parts = {
                        s.substr(0, first), s.substr(first, second - first), s.substr(second, third - second), s.substr(third)};
                    vector<string> broken;  // the parts that break a rule
                    for (const string& part : parts) {
                        if (!valid(part)) broken.push_back(part);
                    }
                    if (broken.empty()) {
                        answers.push_back(parts[0] + "." + parts[1] + "." + parts[2] + "." + parts[3]);
                    }
                }
            }
        }
        return answers;
    }

private:
    static bool valid(const string& part) {
        return part.size() >= 1 && part.size() <= 3 && (part == "0" || (part[0] != '0' && stoi(part) <= 255));
    }
};
