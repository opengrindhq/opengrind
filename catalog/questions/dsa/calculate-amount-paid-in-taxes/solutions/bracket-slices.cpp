#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double calculateTax(vector<vector<int>>& brackets, int income) {
        double tax = 0.0;
        int edge = 0;  // where the bracket before this one ended
        for (int i = 0; i < (int)brackets.size(); i++) {
            if (edge >= income) break;
            int upper = brackets[i][0], percent = brackets[i][1];
            int taxed = min(income, upper) - edge;  // the dollars that fall inside this bracket
            double owed = taxed * percent / 100.0;
            tax += owed;
            edge = upper;
        }
        return tax;
    }
};
