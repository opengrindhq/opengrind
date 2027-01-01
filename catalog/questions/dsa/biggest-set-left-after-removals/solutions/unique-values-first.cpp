#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int largestSetSize(vector<int>& first, vector<int>& second) {
        int half = first.size() / 2;
        unordered_set<int> firstValues(first.begin(), first.end());
        unordered_set<int> secondValues(second.begin(), second.end());
        int shared = 0;
        for (int v : firstValues) {
            if (secondValues.count(v)) shared++;
        }
        int ownFirst = (int)firstValues.size() - shared;
        int ownSecond = (int)secondValues.size() - shared;
        // A value only one list has can be kept nowhere else, so these fill the places first.
        int keptFirst = min(ownFirst, half);
        int keptSecond = min(ownSecond, half);
        // A shared value can use a leftover place in either list.
        int spare = (half - keptFirst) + (half - keptSecond);
        int keptShared = min(shared, spare);
        return keptFirst + keptSecond + keptShared;
    }
};
