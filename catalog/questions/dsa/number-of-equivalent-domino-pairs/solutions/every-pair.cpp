#include <vector>
using namespace std;

class Solution {
public:
    int numEquivDominoPairs(vector<vector<int>>& dominoes) {
        int n = dominoes.size();
        int total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int a = dominoes[i][0], b = dominoes[i][1];
                int c = dominoes[j][0], d = dominoes[j][1];
                bool as_written = a == c && b == d;
                bool turned = a == d && b == c;
                bool matches = as_written || turned;
                if (matches) {
                    total += 1;
                }
            }
        }
        return total;
    }
};
