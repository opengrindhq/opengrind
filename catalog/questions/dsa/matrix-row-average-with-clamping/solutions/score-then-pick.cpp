#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> fittestRows(vector<vector<int>>& oxygen) {
        // First pass: one score for each row.
        vector<int> scores;
        for (const vector<int>& row : oxygen) {
            int total = 0;
            for (int v : row) {
                int counted = (v >= 1 && v <= 100) ? v : 0;
                total += counted;
            }
            int whole = total / 3, left = total % 3;
            int score = left == 2 ? whole + 1 : whole;  // 2 left over is past the half
            scores.push_back(score);
        }
        int best = *max_element(scores.begin(), scores.end());
        if (best < 70) return {};
        // Second pass: every row that has the best score.
        vector<int> rows;
        for (int i = 0; i < (int)scores.size(); i++) {
            if (scores[i] == best) rows.push_back(i);
        }
        return rows;
    }
};
