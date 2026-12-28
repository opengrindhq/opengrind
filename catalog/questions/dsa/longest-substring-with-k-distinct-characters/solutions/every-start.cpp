#include <algorithm>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int longestExactDistinct(string s, int k) {
        int n = s.size(), best = 0;
        for (int start = 0; start < n; start++) {
            unordered_set<char> seen;
            int shortest = 0;  // letters read until there are k different ones
            while (start + shortest < n && (int)seen.size() < k) {
                seen.insert(s[start + shortest]);
                shortest++;
            }
            int longest = shortest;
            if ((int)seen.size() < k) break;  // the string ran out, and it will for every later start too
            for (int end = start + shortest; end < n; end++) {
                seen.insert(s[end]);
                if ((int)seen.size() > k) break;  // every longer one holds this letter too
                longest++;
            }
            best = max(best, longest);
        }
        return best;
    }
};
