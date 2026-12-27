#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    // The fewest edits that turn a into b. Row i is for the first i letters of a, column j for the first j of b.
    int editDistance(const string& a, const string& b) {
        vector<int> prev(b.size() + 1), cur(b.size() + 1);
        for (size_t j = 0; j <= b.size(); j++) prev[j] = (int)j;  // an empty start of a: insert every letter
        for (size_t i = 1; i <= a.size(); i++) {
            char x = a[i - 1];
            cur[0] = (int)i;  // an empty start of b: delete every letter
            for (size_t j = 1; j <= b.size(); j++) {
                char y = b[j - 1];
                int corner = prev[j - 1];
                // Delete x (above), insert y (left), or replace x with y (corner), which is free when they match.
                int fewest = min({prev[j] + 1, cur[j - 1] + 1, corner + (x != y)});
                cur[j] = fewest;
            }
            swap(prev, cur);
        }
        return prev[b.size()];
    }

    string closestWord(string query, vector<string>& words) {
        string best;
        int bestDist = -1;
        for (string& w : words) {
            int dist = editDistance(query, w);
            if (bestDist < 0 || dist < bestDist || (dist == bestDist && w < best)) {
                best = w;
                bestDist = dist;
            }
        }
        return best;
    }
};
