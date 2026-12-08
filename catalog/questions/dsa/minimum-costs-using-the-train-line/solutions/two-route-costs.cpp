#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minCosts(vector<int>& regular, vector<int>& express, int expressCost) {
        int regularCost = 0;
        int expressRoute = expressCost;
        vector<int> result{0};
        for (size_t i = 0; i < regular.size(); i++) {
            int newRegular = min(regularCost, expressRoute) + regular[i];
            int newExpress = min(expressRoute, regularCost + expressCost) + express[i];
            regularCost = newRegular;
            expressRoute = newExpress;
            result.push_back(min(regularCost, expressRoute));
        }
        return result;
    }
};
