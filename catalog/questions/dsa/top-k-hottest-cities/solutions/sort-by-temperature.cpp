#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> hottestCities(vector<string>& names, vector<int>& temps, int k) {
        // The positions, hottest city first. A position leads to both lists.
        vector<int> order(temps.size());
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return temps[a] > temps[b]; });
        vector<string> result;
        for (int i = 0; i < k; i++) {
            int city = order[i];
            result.push_back(names[city]);
        }
        return result;
    }
};
