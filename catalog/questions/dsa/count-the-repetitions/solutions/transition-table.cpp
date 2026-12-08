#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int getMaxRepetitions(string s1, int n1, string s2, int n2) {
        int len2 = s2.size();
        vector<int> nextPos(len2, 0), completed(len2, 0);
        for (int start = 0; start < len2; start++) {
            int pos = start, count = 0;
            for (char ch : s1) {
                if (ch == s2[pos]) {
                    pos++;
                    if (pos == len2) {
                        pos = 0;
                        count++;
                    }
                }
            }
            nextPos[start] = pos;
            completed[start] = count;
        }
        long long total = 0;
        int pos = 0;
        for (int i = 0; i < n1; i++) {
            total += completed[pos];
            pos = nextPos[pos];
        }
        return (int)(total / n2);
    }
};
