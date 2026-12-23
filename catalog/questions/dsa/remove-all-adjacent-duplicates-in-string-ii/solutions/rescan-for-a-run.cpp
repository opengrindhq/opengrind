#include <string>
using namespace std;

class Solution {
public:
    string removeDuplicates(string s, int k) {
        const string alphabet = "abcdefghijklmnopqrstuvwxyz";
        while (true) {
            bool found = false;
            for (char c : alphabet) {
                size_t idx = s.find(string(k, c));
                if (idx != string::npos) {
                    s = s.substr(0, idx) + s.substr(idx + k);
                    found = true;
                    break;
                }
            }
            if (!found) return s;
        }
    }
};
