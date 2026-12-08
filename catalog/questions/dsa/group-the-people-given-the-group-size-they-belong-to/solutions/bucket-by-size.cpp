#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> groupThePeople(vector<int>& groupSizes) {
        vector<vector<int>> groups;
        // piles[s] holds the people still waiting for a group of size s.
        vector<vector<int>> piles(groupSizes.size() + 1);
        for (int person = 0; person < (int)groupSizes.size(); person++) {
            int size = groupSizes[person];
            piles[size].push_back(person);
            if ((int)piles[size].size() == size) {
                groups.push_back(piles[size]);
                piles[size].clear();
            }
        }
        return groups;
    }
};
