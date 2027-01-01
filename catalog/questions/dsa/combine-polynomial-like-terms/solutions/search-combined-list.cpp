#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<long long>> combineLikeTerms(vector<long long>& coefficients, vector<int>& degrees) {
        vector<vector<long long>> combined;
        for (size_t i = 0; i < coefficients.size(); i++) {
            long long coefficient = coefficients[i];
            int degree = degrees[i];
            size_t place = 0;
            while (place < combined.size() && combined[place][1] != degree) place++;
            if (place == combined.size()) combined.push_back({0, degree});
            combined[place][0] += coefficient;
        }
        sort(combined.begin(), combined.end(),
             [](const vector<long long>& a, const vector<long long>& b) { return a[1] > b[1]; });
        vector<vector<long long>> result;
        for (const auto& entry : combined) {
            if (entry[0] != 0) result.push_back(entry);
        }
        return result;
    }
};
