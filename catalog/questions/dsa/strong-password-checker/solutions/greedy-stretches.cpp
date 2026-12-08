#include <algorithm>
#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int strongPasswordChecker(string password) {
        int n = password.size();
        bool lower = false, upper = false, digit = false;
        for (char c : password) {
            if (islower(c)) lower = true;
            if (isupper(c)) upper = true;
            if (isdigit(c)) digit = true;
        }
        int missing = 3 - lower - upper - digit;
        vector<int> stretches;  // lengths of runs of three or more equal characters
        for (int i = 0; i < n;) {
            int j = i;
            while (j < n && password[j] == password[i]) j++;
            if (j - i >= 3) stretches.push_back(j - i);
            i = j;
        }
        if (n < 6) return max(6 - n, missing);
        int replace = 0;  // replacements the stretches need
        for (int L : stretches) replace += L / 3;
        if (n <= 20) return max(missing, replace);
        int extra = n - 20;  // deletions the length forces
        // Cheapest first: 1 deletion for remainder 0, 2 for remainder 1, 3 otherwise.
        int costs[3] = {1, 2, 3};
        for (int r = 0; r < 3; r++) {
            for (size_t idx = 0; idx < stretches.size(); idx++) {
                int L = stretches[idx];
                if (L % 3 == r && extra >= costs[r]) {
                    extra -= costs[r];
                    stretches[idx] = L - costs[r];
                    replace--;
                }
            }
        }
        // Once those are used up, every three more deletions save one more replacement.
        replace -= min(extra / 3, replace);
        return (n - 20) + max(missing, replace);
    }
};
