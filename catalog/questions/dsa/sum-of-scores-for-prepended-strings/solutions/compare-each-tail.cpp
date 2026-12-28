#include <string>
using namespace std;

class Solution {
public:
    long long sumScores(string s) {
        int n = s.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            int score = 0;
            while (start + score < n && s[score] == s[start + score]) {
                score++;
            }
            total += score;
        }
        return total;
    }
};
