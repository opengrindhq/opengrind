#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> allStrings(vector<char>& chars) {
        vector<string> result;
        vector<string> strings = {""};
        for (size_t size = 1; size <= chars.size(); size++) {
            vector<string> grown;
            for (const string& s : strings) {
                for (char c : chars) {
                    string longer = s + c;
                    grown.push_back(longer);
                    if (size >= 3 && allDifferent(longer)) result.push_back(longer);
                }
            }
            strings = move(grown);
        }
        return result;
    }

private:
    bool allDifferent(const string& s) {
        vector<bool> seen(128, false);
        for (char c : s) {
            if (seen[c]) return false;
            seen[c] = true;
        }
        return true;
    }
};
