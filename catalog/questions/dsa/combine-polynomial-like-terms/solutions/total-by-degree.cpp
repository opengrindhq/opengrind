#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<long long>> combineLikeTerms(vector<long long>& coefficients, vector<int>& degrees) {
        map<int, long long> totals;
        for (size_t i = 0; i < coefficients.size(); i++) {
            long long before = totals[degrees[i]];
            long long total = before + coefficients[i];
            totals[degrees[i]] = total;
        }
        // The map keeps its degrees in order, so walk it backwards: highest first.
        vector<vector<long long>> result;
        for (auto it = totals.rbegin(); it != totals.rend(); ++it) {
            int degree = it->first;
            long long kept = it->second;
            if (kept != 0) result.push_back({kept, degree});
        }
        return result;
    }
};
