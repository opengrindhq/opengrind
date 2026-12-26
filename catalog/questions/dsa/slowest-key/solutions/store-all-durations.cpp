#include <algorithm>
#include <functional>
#include <string>
#include <utility>
#include <vector>

using namespace std;

class Solution {
public:
    char slowestKey(vector<int>& release_times, string keys_pressed) {
        vector<pair<int, char>> pairs = {{release_times[0], keys_pressed[0]}};
        for (size_t i = 1; i < release_times.size(); ++i) {
            pairs.push_back({release_times[i] - release_times[i - 1], keys_pressed[i]});
        }
        sort(pairs.begin(), pairs.end(), greater<pair<int, char>>());
        return pairs[0].second;
    }
};
