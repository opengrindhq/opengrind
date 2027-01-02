#include <algorithm>
#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string makeLargestSpecial(string s) {
        if (s.empty()) return "";
        vector<string> pieces;
        int balance = 0;
        size_t start = 0;
        for (size_t i = 0; i < s.size(); i++) {
            balance += s[i] == '1' ? 1 : -1;
            if (balance == 0) {
                string piece = s.substr(start, i + 1 - start);
                string inside = makeLargestSpecial(piece.substr(1, piece.size() - 2));
                pieces.push_back("1" + inside + "0");
                start = i + 1;
            }
        }
        vector<string> ordered = pieces;
        sort(ordered.begin(), ordered.end(), greater<string>());
        string result;
        for (const string& best : ordered) {
            result += best;
        }
        return result;
    }
};
