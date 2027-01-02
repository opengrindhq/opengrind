#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> allStrings(vector<char>& chars) {
        vector<string> result;
        vector<bool> used(chars.size(), false);
        string current;
        extend(chars, used, current, result);
        return result;
    }

private:
    void extend(vector<char>& chars, vector<bool>& used, string& current, vector<string>& result) {
        if (current.size() >= 3) {
            string word = current;
            result.push_back(word);
        }
        for (size_t i = 0; i < chars.size(); i++) {
            if (used[i]) continue;
            used[i] = true;
            current.push_back(chars[i]);
            extend(chars, used, current, result);
            current.pop_back();
            used[i] = false;
        }
    }
};
