#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int distributeCandies(vector<int>& candyType) {
        int half = (int)candyType.size() / 2; // how many candies she eats
        unordered_set<int> types; // each type once, however many candies have it
        for (int candy : candyType) {
            types.insert(candy);
        }
        return min((int)types.size(), half);
    }
};
