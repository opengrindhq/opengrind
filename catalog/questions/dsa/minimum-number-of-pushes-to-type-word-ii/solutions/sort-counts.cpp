#include <algorithm>
#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumPushes(string word) {
        vector<int> counts(26, 0);
        for (char ch : word) counts[ch - 'a']++;
        sort(counts.begin(), counts.end(), greater<int>());
        int total = 0;
        for (int rank = 0; rank < 26; rank++) {
            int count = counts[rank];
            // Eight keys, so the first eight letters cost one press, the next eight two, and so on.
            int presses = rank / 8 + 1;
            int cost = count * presses;
            total += cost;
        }
        return total;
    }
};
