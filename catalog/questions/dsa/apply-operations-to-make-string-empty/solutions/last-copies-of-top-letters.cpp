#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string lastNonEmptyString(string s) {
        vector<int> count(26, 0), last(26, 0);
        for (int i = 0; i < (int)s.size(); i++) {
            int c = s[i] - 'a';
            count[c]++;
            last[c] = i;
        }

        int top = *max_element(count.begin(), count.end());
        string answer;
        for (int i = 0; i < (int)s.size(); i++) {
            int c = s[i] - 'a';
            if (count[c] == top && last[c] == i) answer += s[i];
        }
        return answer;
    }
};
