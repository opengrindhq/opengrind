#include <vector>
using namespace std;

class Solution {
public:
    double calculateTax(vector<vector<int>>& brackets, int income) {
        int cents = 0;  // one dollar at p percent owes p cents
        for (int dollar = 1; dollar <= income; dollar++) {
            // The first bracket that reaches this dollar is the one that taxes it.
            for (int i = 0; i < (int)brackets.size(); i++) {
                int upper = brackets[i][0], percent = brackets[i][1];
                if (dollar <= upper) {
                    cents += percent;
                    break;
                }
            }
        }
        return cents / 100.0;
    }
};
