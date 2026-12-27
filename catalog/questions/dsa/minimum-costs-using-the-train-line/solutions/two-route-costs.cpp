#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minCosts(vector<int>& regular, vector<int>& express, int expressCost) {
        int onRegular = 0;
        // Being on express at stop 0 means the switch fee is already paid.
        int onExpress = expressCost;
        vector<int> result{0};
        for (size_t i = 0; i < regular.size(); i++) {
            int switched = onRegular + expressCost;
            int newRegular = min(onRegular, onExpress) + regular[i];
            int newExpress = min(onExpress, switched) + express[i];
            onRegular = newRegular;
            onExpress = newExpress;
            result.push_back(min(onRegular, onExpress));
        }
        return result;
    }
};
