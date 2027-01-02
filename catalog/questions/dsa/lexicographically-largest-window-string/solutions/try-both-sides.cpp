#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string largestWindowString(string s) {
        string answer = s.empty() ? "" : best(s);
        return answer;
    }

private:
    // Largest string that can be built from a window that isn't empty.
    string best(const string& window) {
        char top = *max_element(window.begin(), window.end());
        string result;
        for (int i = 0; i < (int)window.size(); i++) {
            if (window[i] != top) continue;
            string rest;
            for (string side : {"left", "right"}) {
                string kept = side == "left" ? window.substr(0, i) : window.substr(i + 1);
                if (!kept.empty()) rest = max(rest, best(kept));
            }
            string candidate = top + rest;
            if (candidate > result) result = candidate;
        }
        return result;
    }
};
