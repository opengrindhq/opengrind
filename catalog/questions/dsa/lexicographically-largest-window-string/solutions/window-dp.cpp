#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string largestWindowString(string s) {
        int n = s.size();
        // memo[l][r] is the largest string the window l..r can build; "" means not worked out yet.
        vector<vector<string>> memo(n, vector<string>(n));
        string answer = best(s, 0, n - 1, memo);
        return answer;
    }

private:
    string best(const string& s, int l, int r, vector<vector<string>>& memo) {
        if (l > r) return "";
        if (!memo[l][r].empty()) return memo[l][r];
        char top = *max_element(s.begin() + l, s.begin() + r + 1);
        string result;
        for (int i = l; i <= r; i++) {
            if (s[i] != top) continue;
            string right = best(s, i + 1, r, memo);
            string left = best(s, l, i - 1, memo);
            string rest = max(right, left);
            string candidate = top + rest;
            if (candidate > result) result = candidate;
        }
        memo[l][r] = result;
        return result;
    }
};
