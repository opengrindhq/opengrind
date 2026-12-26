#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distributeCandies(int candies, int numPeople) {
        vector<int> result(numPeople, 0);
        int gift = 1, person = 0;
        while (candies > 0) {
            // The amount is the gift size, or the candies left if that is less.
            int amount = min(gift, candies);
            result[person] += amount;
            candies -= amount;
            gift++;
            person = (person + 1) % numPeople;
        }
        return result;
    }
};
