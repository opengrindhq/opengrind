#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int distributeCandies(vector<int>& candyType) {
        int half = (int)candyType.size() / 2; // how many candies she eats
        vector<int> ordered(candyType); // a sorted copy: equal types end up side by side
        sort(ordered.begin(), ordered.end());
        int types = 1; // the first candy starts the first type
        for (int i = 1; i < (int)ordered.size(); i++) {
            int before = ordered[i - 1];
            int value = ordered[i];
            if (value != before) {
                types += 1;
            }
        }
        return min(types, half);
    }
};
