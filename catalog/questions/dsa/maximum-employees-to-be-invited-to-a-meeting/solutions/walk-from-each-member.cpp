#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumInvitations(vector<int>& favorite) {
        int n = favorite.size();
        // longest[v] is the longest line that ends at v and counts v itself. It stays 0 unless v is in a pair.
        vector<int> longest(n, 0);
        int bestRing = 0;
        for (int start = 0; start < n; start++) {
            int cur = start;
            unordered_set<int> seen = {start};
            while (favorite[favorite[cur]] != cur && !seen.count(favorite[cur])) {
                cur = favorite[cur];
                seen.insert(cur);
            }
            int length = seen.size();
            if (favorite[favorite[cur]] == cur) longest[cur] = max(longest[cur], length);
            else if (favorite[cur] == start) bestRing = max(bestRing, length);
        }
        int pairTotal = 0;
        for (int line : longest) pairTotal += line;
        return max(bestRing, pairTotal);
    }
};
