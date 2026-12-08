#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> partition(string s) {
        vector<vector<string>> result;
        vector<string> current;
        walk(s, 0, current, result);
        return result;
    }

private:
    void walk(const string& s, int start, vector<string>& current, vector<vector<string>>& result) {
        if (start == (int)s.size()) {
            result.push_back(current);
            return;
        }
        for (int end = start + 1; end <= (int)s.size(); end++) {
            if (isPalindrome(s, start, end - 1)) {
                current.push_back(s.substr(start, end - start));
                walk(s, end, current, result);
                current.pop_back();
            }
        }
    }

    bool isPalindrome(const string& s, int lo, int hi) {
        while (lo < hi) {
            if (s[lo++] != s[hi--]) return false;
        }
        return true;
    }
};
