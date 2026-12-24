#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numOfMinutes(int n, int headId, vector<int>& manager, vector<int>& informTime) {
        int latest = 0;
        for (int employee = 0; employee < n; employee++) {
            int total = 0;
            int boss = employee;
            while (manager[boss] != -1) {
                boss = manager[boss];
                int wait = informTime[boss];
                total += wait;
            }
            latest = max(latest, total);
        }
        return latest;
    }
};
