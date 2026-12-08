#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string categoryHighestAverage(vector<string>& categories, vector<int>& values) {
        vector<string> order;
        unordered_map<string, pair<long long, long long>> totals;
        for (size_t i = 0; i < categories.size(); i++) {
            if (totals.find(categories[i]) == totals.end()) {
                order.push_back(categories[i]);
            }
            totals[categories[i]].first += values[i];
            totals[categories[i]].second += 1;
        }
        string best = order[0];
        long long bestSum = totals[best].first, bestCount = totals[best].second;
        for (size_t k = 1; k < order.size(); k++) {
            long long s = totals[order[k]].first, c = totals[order[k]].second;
            if (s * bestCount > bestSum * c) {
                best = order[k];
                bestSum = s;
                bestCount = c;
            }
        }
        return best;
    }
};
