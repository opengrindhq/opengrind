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
        for (int L : stretches) {
            int breaks = L / 3;  // every third character of the stretch
            replace += breaks;
        }
        if (n <= 20) return max(missing, replace);
        int forced = n - 20;  // deletions the length forces
        int extra = forced;  // the ones not spent yet
        // Every replacement saved is worth the same, so pay for the cheapest ones first.
        for (int cost = 1; cost <= 3; cost++) {
            for (size_t idx = 0; idx < stretches.size(); idx++) {
                int L = stretches[idx];
                int need = L % 3 + 1;  // deletions that take its last replacement away
                if (need == cost && extra >= cost) {
                    extra -= cost;
                    stretches[idx] = L - cost;
                    replace--;
                }
            }
        }
        // Once those are used up, every three more deletions save one more replacement.
        replace -= min(extra / 3, replace);
        return forced + max(missing, replace);
    }
};
