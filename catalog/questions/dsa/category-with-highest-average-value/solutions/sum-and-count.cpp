#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string categoryHighestAverage(vector<string>& categories, vector<int>& values) {
        unordered_map<string, pair<long long, long long>> totals;  // category -> (total, number of rows)
        vector<string> names;  // in order of first appearance
        for (size_t i = 0; i < categories.size(); i++) {
            const string& name = categories[i];
            if (totals.find(name) == totals.end()) names.push_back(name);
            auto& entry = totals[name];
            entry.first += values[i];
            entry.second += 1;
        }
        string best = names[0];
        long long bestTotal = totals[best].first, bestCount = totals[best].second;
        for (size_t k = 1; k < names.size(); k++) {
            const string& rival = names[k];
            long long rivalTotal = totals[rival].first, rivalCount = totals[rival].second;
            // rivalTotal / rivalCount > bestTotal / bestCount, without dividing
            long long rivalScaled = rivalTotal * bestCount;
            long long bestScaled = bestTotal * rivalCount;
            if (rivalScaled > bestScaled) {
                best = rival;
                bestTotal = rivalTotal;
                bestCount = rivalCount;
            }
        }
        return best;
    }
};
