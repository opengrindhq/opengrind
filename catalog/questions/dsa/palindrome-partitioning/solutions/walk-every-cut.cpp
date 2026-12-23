#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> partition(string s) {
        vector<vector<string>> result;
        vector<string> current;  // the pieces taken so far, shared by every call
        walk(s, 0, current, result);
        return result;
    }

private:
    void walk(const string& s, int start, vector<string>& current, vector<vector<string>>& result) {
        if (start == (int)s.size()) {
            vector<string> cut = current;  // a copy: current keeps changing
            result.push_back(cut);
            return;
        }
        for (int end = start + 1; end <= (int)s.size(); end++) {
            string piece = s.substr(start, end - start);
            string mirrored(piece.rbegin(), piece.rend());
            if (piece == mirrored) {
                current.push_back(piece);
                walk(s, end, current, result);
                current.pop_back();
            }
        }
    }
};
