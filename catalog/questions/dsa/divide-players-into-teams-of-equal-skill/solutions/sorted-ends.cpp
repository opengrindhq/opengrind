#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long dividePlayers(vector<int>& skill) {
        vector<int> ranked = skill;
        sort(ranked.begin(), ranked.end());
        int n = ranked.size();
        int target = ranked[0] + ranked[n - 1];
        long long total = 0;
        for (int i = 0; i < n / 2; i++) {
            int j = n - 1 - i;
            int weaker = ranked[i], stronger = ranked[j];
            int team = weaker + stronger;
            // The weakest and strongest players left must share a team, so a wrong sum ends it.
            if (team != target) return -1;
            long long product = (long long)weaker * stronger;
            total += product;
        }
        return total;
    }
};
