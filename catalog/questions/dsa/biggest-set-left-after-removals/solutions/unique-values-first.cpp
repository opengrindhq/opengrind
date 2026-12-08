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
        int onlyFirst = min((int)firstValues.size() - shared, half);
        int onlySecond = min((int)secondValues.size() - shared, half);
        int spare = (half - onlyFirst) + (half - onlySecond);
        return onlyFirst + onlySecond + min(shared, spare);
    }
};
