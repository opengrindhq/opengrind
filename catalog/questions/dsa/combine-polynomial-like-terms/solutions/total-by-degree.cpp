#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<long long>> combineLikeTerms(vector<long long>& coefficients, vector<int>& degrees) {
        map<int, long long> totals;
        for (size_t i = 0; i < coefficients.size(); i++) {
            totals[degrees[i]] += coefficients[i];
        }
        vector<vector<long long>> result;
        for (auto it = totals.rbegin(); it != totals.rend(); ++it) {
            if (it->second != 0) result.push_back({it->second, it->first});
        }
        return result;
    }
};
