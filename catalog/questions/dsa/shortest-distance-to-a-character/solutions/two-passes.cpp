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
            if (last >= 0) answer[i] = i - last;
        }
        last = -1;
        for (int i = n - 1; i >= 0; i--) {
            if (s[i] == c) last = i;
            if (last >= 0) answer[i] = min(answer[i], last - i);
        }
        return answer;
    }
};
