#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int garbageCollection(vector<string>& garbage, vector<int>& travel) {
        int n = garbage.size();
        long long total = 0;
        // Last house holding metal, paper and glass, or -1 if none does.
        int last[3] = {-1, -1, -1};
        for (int i = 0; i < n; i++) {
            total += garbage[i].size();
            for (char ch : garbage[i]) {
                int kind = ch == 'M' ? 0 : (ch == 'P' ? 1 : 2);
                last[kind] = i;
            }
        }
        // drive[i] is the number of minutes from house 0 to house i.
        vector<long long> drive(n, 0);
        for (int i = 0; i + 1 < n; i++) drive[i + 1] = drive[i] + travel[i];
        for (int kind = 0; kind < 3; kind++) {
            if (last[kind] >= 0) total += drive[last[kind]];
        }
        return (int)total;
    }
};
