#include <algorithm>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long minTotalCost(vector<int>& xs, vector<int>& ys, vector<int>& num_people) {
        long long total = 0;
        vector<pair<int, int>> x_pairs, y_pairs;
        for (size_t i = 0; i < xs.size(); i++) {
            total += num_people[i];
            x_pairs.push_back({xs[i], num_people[i]});
            y_pairs.push_back({ys[i], num_people[i]});
        }
        sort(x_pairs.begin(), x_pairs.end());
        sort(y_pairs.begin(), y_pairs.end());
        int best_x = middle(x_pairs, total);
        int best_y = middle(y_pairs, total);
        long long cost = 0;
        for (size_t i = 0; i < xs.size(); i++) {
            long long across = abs(xs[i] - best_x);
            long long down = abs(ys[i] - best_y);
            long long distance = across + down;
            long long piece = num_people[i] * distance;
            cost += piece;
        }
        return cost;
    }

private:
    int middle(const vector<pair<int, int>>& pairs, long long total) {
        long long behind = 0;
        for (auto& [coord, weight] : pairs) {
            behind += weight;                 // the weight at or before this coordinate
            long long ahead = total - behind; // the weight after it
            // One step further would cost `behind` more and save `ahead`.
            if (behind >= ahead) return coord;
        }
        return pairs.back().first;
    }
};
