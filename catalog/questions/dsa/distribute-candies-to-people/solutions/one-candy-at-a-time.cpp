#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distributeCandies(int candies, int numPeople) {
        vector<int> result(numPeople, 0);
        int person = 0, gift = 1, givenInGift = 0;
        for (int i = 0; i < candies; i++) {
            result[person] += 1;
            givenInGift++;
            if (givenInGift == gift) {
                // The gift is complete: move to the next person, with a gift one candy bigger.
                givenInGift = 0;
                gift++;
                person = (person + 1) % numPeople;
            }
        }
        return result;
    }
};
