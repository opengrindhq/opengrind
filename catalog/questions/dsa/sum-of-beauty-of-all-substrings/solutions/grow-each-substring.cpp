#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int beautySum(string s) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            vector<int> counts(26, 0);
            for (int end = start; end < n; end++) {
                char letter = s[end];
                counts[letter - 'a']++;
                int most = 0, least = INT_MAX;
                for (int c : counts) {
                    if (c > 0) {
                        most = max(most, c);
                        least = min(least, c);
                    }
                }
                int beauty = most - least;
                total += beauty;
            }
        }
        return total;
    }
};
