#include <string>
#include <vector>
using namespace std;

class Solution {
    string flip(string text, int start, int k) {
        for (int j = start; j < start + k; j++) text[j] = text[j] == '0' ? '1' : '0';
        return text;
    }

public:
    int countReachable(string s, int k) {
        const int MOD = 1000000007;
        int windows = (int)s.size() - k + 1;
        vector<string> reached = {s};
        for (int start = 0; start < windows; start++) {
            // No flipped string is in the list already, so none needs a check.
            vector<string> flipped;
            for (const string& text : reached) flipped.push_back(flip(text, start, k));
            reached.insert(reached.end(), flipped.begin(), flipped.end());
        }
        return reached.size() % MOD;
    }
};
