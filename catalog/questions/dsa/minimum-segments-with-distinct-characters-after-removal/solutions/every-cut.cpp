#include <algorithm>
#include <climits>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minSegments(string s) {
        int best = INT_MAX;
        // A letter that isn't in s deletes nothing, so it never does better than one that is.
        for (char letter : set<char>(s.begin(), s.end())) {
            string t;
            for (char ch : s) {
                if (ch != letter) t += ch;
            }
            // plans[i]: the first i letters of t, cut into the fewest segments
            vector<vector<string>> plans(1);
            for (int i = 1; i <= (int)t.size(); i++) {
                vector<string> shortest;
                for (int j = 0; j < i; j++) {
                    // The last segment runs from j to i. Keep it only when its letters all differ.
                    string segment = t.substr(j, i - j);
                    if (set<char>(segment.begin(), segment.end()).size() != segment.size()) continue;
                    if (shortest.empty() || plans[j].size() + 1 < shortest.size()) {
                        shortest = plans[j];
                        shortest.push_back(segment);
                    }
                }
                plans.push_back(shortest);
            }
            vector<string> plan = plans[t.size()];
            int count = plan.size();
            best = min(best, count);
        }
        return best;
    }
};
