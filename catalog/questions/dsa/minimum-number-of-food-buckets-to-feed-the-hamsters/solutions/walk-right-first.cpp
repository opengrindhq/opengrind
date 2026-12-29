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
            bool fed = hamsters[i] == 'H' && ((i > 0 && food[i - 1]) || (i + 1 < n && food[i + 1]));
            if (hamsters[i] != 'H' || fed) continue;
            // A hungry hamster takes a bucket on its right if it can; that spot may feed the next one too.
            int spot;
            if (i + 1 < n && hamsters[i + 1] == '.') {
                spot = i + 1;
            } else if (i > 0 && hamsters[i - 1] == '.') {
                spot = i - 1;
            } else {
                return -1;
            }
            food[spot] = true;
            count++;
        }
        return count;
    }
};
