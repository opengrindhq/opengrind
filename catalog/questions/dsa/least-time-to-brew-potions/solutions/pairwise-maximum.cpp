#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minTime(vector<int>& skill, vector<int>& mana) {
        int n = skill.size(), m = mana.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + skill[i];
        long long total = 0;
        for (int j = 0; j + 1 < m; j++) {
            long long a = mana[j], b = mana[j + 1];
            long long gap = 0;
            for (int i = 0; i < n; i++) {
                // Each time is counted from its own potion's start.
                long long leaves = a * prefix[i + 1];
                long long arrives = b * prefix[i];
                long long need = leaves - arrives;
                gap = max(gap, need);
            }
            total += gap;
        }
        return total + prefix[n] * mana[m - 1];
    }
};
