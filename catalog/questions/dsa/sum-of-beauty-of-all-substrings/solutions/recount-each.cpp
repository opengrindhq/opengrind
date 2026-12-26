#include <algorithm>
#include <climits>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    int beautySum(string s) {
        int n = s.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                unordered_map<char, int> counts;
                for (int i = start; i <= end; i++) {
                    counts[s[i]]++;
                }
                int most = 0, least = INT_MAX;
                for (const auto& entry : counts) {
                    most = max(most, entry.second);
                    least = min(least, entry.second);
                }
                int beauty = most - least;
                total += beauty;
            }
        }
        return total;
    }
};
