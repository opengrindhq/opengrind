#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    bool judgePoint24(vector<int>& cards) {
        vector<double> values(cards.begin(), cards.end());
        return canReach24(values);
    }

private:
    bool canReach24(const vector<double>& values) {
        if (values.size() == 1) return fabs(values[0] - 24) < 1e-6;
        for (size_t i = 0; i < values.size(); i++) {
            for (size_t j = 0; j < values.size(); j++) {
                if (i == j) continue;
                vector<double> rest;
                for (size_t k = 0; k < values.size(); k++) {
                    if (k != i && k != j) rest.push_back(values[k]);
                }
                double a = values[i], b = values[j];
                vector<double> results = {a + b, a - b, a * b};
                if (fabs(b) > 1e-9) results.push_back(a / b);
                for (double result : results) {
                    rest.push_back(result);
                    bool found = canReach24(rest);
                    rest.pop_back();
                    if (found) return true;
                }
            }
        }
        return false;
    }
};
