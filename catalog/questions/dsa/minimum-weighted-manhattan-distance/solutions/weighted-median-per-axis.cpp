#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long minTotalCost(vector<int>& xs, vector<int>& ys, vector<int>& num_people) {
        return axisCost(xs, num_people) + axisCost(ys, num_people);
    }

private:
    long long axisCost(const vector<int>& coords, const vector<int>& weights) {
        vector<pair<int, int>> pairs;
        long long total = 0;
        for (size_t i = 0; i < coords.size(); i++) {
            pairs.push_back({coords[i], weights[i]});
            total += weights[i];
        }
        sort(pairs.begin(), pairs.end());
        long long running = 0;
        int best = pairs[0].first;
        for (auto &p : pairs) {
            running += p.second;
            if (2 * running >= total) {
                best = p.first;
                break;
            }
        }
        long long cost = 0;
        for (auto &p : pairs) {
            long long d = p.first > best ? p.first - best : best - p.first;
            cost += (long long)p.second * d;
        }
        return cost;
    }
};
