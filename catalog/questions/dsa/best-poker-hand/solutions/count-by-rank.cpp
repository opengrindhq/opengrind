#include <algorithm>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    string bestHand(vector<int>& ranks, vector<char>& suits) {
        unordered_set<char> distinctSuits;
        for (char suit : suits) distinctSuits.insert(suit);
        if (distinctSuits.size() == 1) return "Flush";
        unordered_map<int, int> counts;
        int most = 0;
        for (int rank : ranks) {
            int count = counts[rank] + 1;
            counts[rank] = count;
            most = max(most, count);  // the biggest group of one rank so far
        }
        if (most >= 3) return "Three of a Kind";
        if (most == 2) return "Pair";
        return "High Card";
    }
};
