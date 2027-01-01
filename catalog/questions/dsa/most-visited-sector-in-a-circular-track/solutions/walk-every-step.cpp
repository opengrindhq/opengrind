#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mostVisited(int n, vector<int>& rounds) {
        vector<int> visits(n + 1, 0);
        int current = rounds[0];
        visits[current]++;
        for (size_t i = 1; i < rounds.size(); i++) {
            int target = rounds[i];
            while (current != target) {
                current = current % n + 1;
                visits[current]++;
            }
        }
        int top = *max_element(visits.begin(), visits.end());
        vector<int> result;
        for (int sector = 1; sector <= n; sector++) {
            if (visits[sector] == top) result.push_back(sector);
        }
        return result;
    }
};
