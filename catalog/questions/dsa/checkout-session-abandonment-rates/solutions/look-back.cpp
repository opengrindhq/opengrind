#include <vector>
using namespace std;

class Solution {
public:
    vector<int> checkoutConversionPermille(vector<int>& sessionIds, vector<int>& steps, int flowLength) {
        vector<int> reached(flowLength);
        for (size_t i = 0; i < steps.size(); i++) {
            int session = sessionIds[i], step = steps[i];
            bool repeat = false;
            for (size_t earlier = 0; earlier < i; earlier++) {
                if (sessionIds[earlier] == session && steps[earlier] == step) {
                    repeat = true;
                    break;
                }
            }
            if (!repeat) {
                reached[step]++;
            }
        }
        vector<int> rates;
        for (int step = 0; step + 1 < flowLength; step++) {
            int here = reached[step];
            int following = reached[step + 1];
            rates.push_back(here == 0 ? 0 : 1000 * following / here);
        }
        return rates;
    }
};
