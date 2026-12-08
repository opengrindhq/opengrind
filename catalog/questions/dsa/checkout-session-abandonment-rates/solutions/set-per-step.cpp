#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> checkoutConversionPermille(vector<int>& sessionIds, vector<int>& steps, int flowLength) {
        vector<unordered_set<int>> seen(flowLength);
        for (size_t i = 0; i < steps.size(); i++) {
            seen[steps[i]].insert(sessionIds[i]);
        }
        vector<int> counts(flowLength);
        for (int s = 0; s < flowLength; s++) {
            counts[s] = (int)seen[s].size();
        }
        vector<int> result(flowLength - 1);
        for (int i = 0; i + 1 < flowLength; i++) {
            result[i] = counts[i] == 0 ? 0 : 1000 * counts[i + 1] / counts[i];
        }
        return result;
    }
};
