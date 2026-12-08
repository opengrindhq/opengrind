#include <algorithm>
#include <map>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string bestHand(vector<int>& ranks, vector<char>& suits) {
        set<char> distinctSuits(suits.begin(), suits.end());
        if (distinctSuits.size() == 1) return "Flush";
        map<int, int> counts;
        int most = 0;
        for (int rank : ranks) most = max(most, ++counts[rank]);
        if (most >= 3) return "Three of a Kind";
        if (most == 2) return "Pair";
        return "High Card";
    }
};
