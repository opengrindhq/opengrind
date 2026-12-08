#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minLamps(string s) {
        int n = s.size();
        vector<bool> lit(n, false);
        for (int i = 0; i < n; i++) {
            if (s[i] == '*') {
                for (int j = i - 1; j <= i + 1; j++)
                    if (j >= 0 && j < n) lit[j] = true;
            }
        }
        int count = 0;
        for (int i = 0; i < n; i++) {
            if (lit[i]) continue;
            count++;
            int spot = (i + 1 < n && s[i + 1] == '.') ? i + 1 : i;
            for (int j = spot - 1; j <= spot + 1; j++)
                if (j >= 0 && j < n) lit[j] = true;
        }
        return count;
    }
};
