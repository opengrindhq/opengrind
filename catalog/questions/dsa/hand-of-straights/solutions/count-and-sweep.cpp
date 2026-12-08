#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    bool isNStraightHand(vector<int>& hand, int groupSize) {
        if (hand.size() % groupSize != 0) return false;
        map<int, int> counts;
        for (int card : hand) counts[card]++;
        for (auto it = counts.begin(); it != counts.end(); ++it) {
            int start = it->first;
            int groupsHere = it->second;
            if (groupsHere == 0) continue;
            for (int value = start; value < start + groupSize; value++) {
                if (counts[value] < groupsHere) return false;
                counts[value] -= groupsHere;
            }
        }
        return true;
    }
};
