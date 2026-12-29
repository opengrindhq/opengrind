#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minOperationsToSort(string s) {
        const long long mod = 1000000007LL;
        string goal = s;
        sort(goal.begin(), goal.end());
        long long moves = 0;
        while (s != goal) {
            int i = (int)s.size() - 1;
            while (s[i] >= s[i - 1]) i--;  // the last drop: a letter smaller than the one just before it
            char high = s[i - 1];
            int j = i;
            while (j + 1 < (int)s.size() && s[j + 1] < high) j++;  // the last letter of the stretch smaller than high
            swap(s[i - 1], s[j]);
            reverse(s.begin() + i, s.end());
            moves++;
        }
        return (int)(moves % mod);
    }
};
