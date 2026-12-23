#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long connectSticks(vector<int>& sticks) {
        vector<long long> pile(sticks.begin(), sticks.end());
        long long total = 0;
        while (pile.size() > 1) {
            vector<long long> ordered = pile;
            sort(ordered.begin(), ordered.end());  // the whole pile again, shortest first
            long long shorter = ordered[0];
            long long longer = ordered[1];
            long long joined = shorter + longer;
            total += joined;
            pile.assign(ordered.begin() + 2, ordered.end());
            pile.push_back(joined);
        }
        return total;
    }
};
