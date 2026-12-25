#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestToChar(string s, char c) {
        int n = (int)s.size();
        vector<int> answer(n, n);
        int last = -1;
        for (int i = 0; i < n; i++) {
            if (s[i] == c) last = i;
            if (last >= 0) {
                int gap = i - last;
                answer[i] = gap;
            }
        }
        last = -1;
        for (int i = n - 1; i >= 0; i--) {
            if (s[i] == c) last = i;
            if (last >= 0) {
                int gap = last - i;
                answer[i] = min(answer[i], gap);
            }
        }
        return answer;
    }
};
