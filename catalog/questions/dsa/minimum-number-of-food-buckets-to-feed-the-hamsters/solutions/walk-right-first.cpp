#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumBuckets(string hamsters) {
        int n = hamsters.size();
        vector<bool> food(n, false);
        int count = 0;
        for (int i = 0; i < n; i++) {
            if (hamsters[i] != 'H') continue;
            if ((i > 0 && food[i - 1]) || (i + 1 < n && food[i + 1])) continue;
            if (i + 1 < n && hamsters[i + 1] == '.') {
                food[i + 1] = true;
            } else if (i > 0 && hamsters[i - 1] == '.') {
                food[i - 1] = true;
            } else {
                return -1;
            }
            count++;
        }
        return count;
    }
};
