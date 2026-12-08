#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> distinctCharSubsequences(string s) {
        vector<string> result;
        vector<bool> used(26, false);
        string chosen;
        function<void(int)> go = [&](int start) {
            for (int i = start; i < (int)s.size(); i++) {
                int k = s[i] - 'a';
                if (used[k]) continue;
                used[k] = true;
                chosen.push_back(s[i]);
                result.push_back(chosen);
                go(i + 1);
                chosen.pop_back();
                used[k] = false;
            }
        };
        go(0);
        return result;
    }
};
