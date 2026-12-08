#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> checkPasswords(vector<string>& passwords, vector<string>& commonWords) {
        string lower = "abcdefghijklmnopqrstuvwxyz";
        string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string digits = "0123456789";
        auto onlyFrom = [](const string& s, const string& chars) {
            return s.find_first_not_of(chars) == string::npos;
        };
        vector<string> result;
        for (const string& pw : passwords) {
            bool weak = pw.size() < 6 || onlyFrom(pw, digits) || onlyFrom(pw, lower) || onlyFrom(pw, upper);
            for (const string& word : commonWords) {
                if (pw.find(word) != string::npos) weak = true;
            }
            result.push_back(weak ? "weak" : "strong");
        }
        return result;
    }
};
