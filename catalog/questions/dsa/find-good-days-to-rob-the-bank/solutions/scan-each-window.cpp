#include <vector>
using namespace std;

class Solution {
public:
    vector<int> goodDaysToRobBank(vector<int>& security, int time) {
        int n = security.size();
        vector<int> days;
        for (int i = time; i < n - time; i++) {
            // Going back from day i: how many steps never rise, up to time of them.
            int before = 0;
            while (before < time && security[i - before - 1] >= security[i - before]) before++;
            // Going on from day i: how many steps never fall, up to time of them.
            int after = 0;
            while (after < time && security[i + after] <= security[i + after + 1]) after++;
            if (before == time && after == time) days.push_back(i);
        }
        return days;
    }
};
