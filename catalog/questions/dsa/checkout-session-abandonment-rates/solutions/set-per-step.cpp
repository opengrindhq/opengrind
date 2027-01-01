#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> checkoutConversionPermille(vector<int>& sessionIds, vector<int>& steps, int flowLength) {
        vector<unordered_set<int>> seen(flowLength);
        for (size_t i = 0; i < steps.size(); i++) {
            int session = sessionIds[i], step = steps[i];
            // A set keeps one copy, so a repeat changes nothing.
            seen[step].insert(session);
        }
        vector<int> rates;
        for (int step = 0; step + 1 < flowLength; step++) {
            int here = (int)seen[step].size();
            int following = (int)seen[step + 1].size();
            rates.push_back(here == 0 ? 0 : 1000 * following / here);
        }
        return rates;
    }
};
