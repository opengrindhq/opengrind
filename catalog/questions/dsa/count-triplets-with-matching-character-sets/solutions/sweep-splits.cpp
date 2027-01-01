#include <algorithm>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long countMatchingTriplets(string s) {
        int n = s.size();
        vector<unordered_map<int, pair<int, int>>> rightGroups = groupRightPieces(s);
        long long total = 0;
        vector<int> last(26, -1);  // each letter's nearest position before m
        for (int m = 1; m < n; m++) {
            last[s[m - 1] - 'a'] = m - 1;
            vector<int> positions = seen(last);
            int mask = 0;
            for (int t = (int)positions.size() - 1; t >= 0; t--) {
                int pos = positions[t];
                mask |= 1 << (s[pos] - 'a');
                int before = t > 0 ? positions[t - 1] : -1;
                long long starts = pos - before;
                auto found = rightGroups[m].find(mask);
                long long ends = found == rightGroups[m].end() ? 0 : found->second.second;
                long long triples = starts * ends;
                total += triples;
            }
        }
        return total;
    }

private:
    vector<unordered_map<int, pair<int, int>>> groupRightPieces(const string& s) {
        int n = s.size();
        // rightGroups[m]: for right pieces starting at m, each set of letters maps to the first end
        // that gives it and to how many ends give it.
        vector<unordered_map<int, pair<int, int>>> rightGroups(n);
        vector<int> first(26, -1);  // each letter's nearest position at or after m
        for (int m = n - 1; m >= 1; m--) {
            first[s[m] - 'a'] = m;
            vector<int> positions = seen(first);
            int mask = 0;
            for (int t = 0; t < (int)positions.size(); t++) {
                int pos = positions[t];
                mask |= 1 << (s[pos] - 'a');
                int after = t + 1 < (int)positions.size() ? positions[t + 1] : n;
                int size = after - pos;
                rightGroups[m][mask] = {pos, size};
            }
        }
        return rightGroups;
    }

    // The positions of the letters seen so far, in increasing order.
    vector<int> seen(const vector<int>& nearest) {
        vector<int> positions;
        for (int p : nearest) {
            if (p >= 0) positions.push_back(p);
        }
        sort(positions.begin(), positions.end());
        return positions;
    }
};
