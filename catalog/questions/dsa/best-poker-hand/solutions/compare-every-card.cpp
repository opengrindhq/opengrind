#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    string bestHand(vector<int>& ranks, vector<char>& suits) {
        unordered_set<char> distinctSuits(suits.begin(), suits.end());
        if (distinctSuits.size() == 1) return "Flush";
        int most = 0;
        for (int rank : ranks) {
            int count = 0;
            for (int other : ranks) {  // read all the cards again, this one included
                if (other == rank) count++;
            }
            most = max(most, count);
        }
        if (most >= 3) return "Three of a Kind";
        if (most == 2) return "Pair";
        return "High Card";
    }
};
