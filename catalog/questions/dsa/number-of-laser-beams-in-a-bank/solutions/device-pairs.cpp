#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfBeams(vector<string>& bank) {
        vector<int> counts(bank.size(), 0);
        // Every device as (row, column), from the top row down.
        vector<pair<int, int>> devices;
        for (int r = 0; r < (int)bank.size(); r++) {
            for (int c = 0; c < (int)bank[r].size(); c++) {
                if (bank[r][c] == '1') {
                    counts[r]++;
                    devices.push_back({r, c});
                }
            }
        }
        int total = 0;
        for (int a = 0; a < (int)devices.size(); a++) {
            int r1 = devices[a].first;
            vector<pair<int, int>> partners;
            for (int b = a + 1; b < (int)devices.size(); b++) {
                int r2 = devices[b].first;
                if (r1 != r2 && !blocked(counts, r1, r2)) partners.push_back(devices[b]);
            }
            total += (int)partners.size();
        }
        return total;
    }

private:
    bool blocked(const vector<int>& counts, int r1, int r2) {
        for (int r = r1 + 1; r < r2; r++) {
            if (counts[r] > 0) return true;
        }
        return false;
    }
};
