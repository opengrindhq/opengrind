#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mostFrequentAdjacentPair(vector<int>& arr) {
        map<pair<int, int>, int> counts;
        pair<int, int> bestPair;
        int best = 0;
        for (size_t i = 0; i + 1 < arr.size(); i++) {
            pair<int, int> p(arr[i], arr[i + 1]);
            int c = ++counts[p];
            if (c > best) {
                best = c;
                bestPair = p;
            }
        }
        return {bestPair.first, bestPair.second};
    }
};
