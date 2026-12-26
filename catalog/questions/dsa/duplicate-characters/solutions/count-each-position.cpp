#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> duplicateCharacters(string s) {
        vector<string> result;
        int n = s.size();
        for (int i = 0; i < n; i++) {
            int count = 0;
            bool first = true;
            for (int j = 0; j < n; j++) {
                if (s[j] == s[i]) {
                    count++;
                    if (j < i) first = false;
                }
            }
            if (first && count > 1) result.push_back(string(1, s[i]) + " " + to_string(count));
        }
        return result;
    }
};
