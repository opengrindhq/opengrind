#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int garbageCollection(vector<string>& garbage, vector<int>& travel) {
        int n = garbage.size();
        int bags = 0;
        // The last house with metal, paper and glass, or -1 if no house has it.
        int last[3] = {-1, -1, -1};
        for (int i = 0; i < n; i++) {
            bags += garbage[i].size();
            for (char ch : garbage[i]) {
                int kind = ch == 'M' ? 0 : (ch == 'P' ? 1 : 2);
                last[kind] = i;
            }
        }
        // drive[i] is the number of minutes from house 0 to house i.
        vector<int> drive(n, 0);
        for (int road = 0; road + 1 < n; road++) drive[road + 1] = drive[road] + travel[road];
        int total = bags;
        for (int stop : last) {
            if (stop >= 0) total += drive[stop];
        }
        return total;
    }
};
