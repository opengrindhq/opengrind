#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countWithPrimeFactors(vector<int>& lows, vector<int>& highs, vector<int>& counts) {
        const int limit = 10000;
        vector<int> distinct(limit + 1, 0);
        for (int p = 2; p <= limit; p++) {
            if (distinct[p] == 0) {
                for (int m = p; m <= limit; m += p) distinct[m]++;
            }
        }
        vector<vector<int>> prefix(11, vector<int>(limit + 1, 0));
        for (int x = 1; x <= limit; x++) {
            for (int k = 0; k <= 10; k++) prefix[k][x] = prefix[k][x - 1];
            prefix[distinct[x]][x]++;
        }
        vector<int> answer;
        for (size_t i = 0; i < lows.size(); i++) {
            int n = counts[i];
            answer.push_back(prefix[n][highs[i]] - prefix[n][lows[i] - 1]);
        }
        return answer;
    }
};
