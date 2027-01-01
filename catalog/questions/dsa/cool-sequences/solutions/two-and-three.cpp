#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> coolSequence(int n) {
        if (n <= 2) return {-1};
        if (n == 3) return {2, 3, 25};
        vector<int> picks = {2, 3};
        long long total = 5;
        int x = 4;
        while ((int)picks.size() < n && x <= 60000) {
            if (x % 2 == 0 || x % 3 == 0) {
                picks.push_back(x);
                total += x;
            }
            x++;
        }
        int over = (int)(total % 6);
        if (over == 0) return picks;
        // left[r] is the first pick after 2 and 3 that leaves r when divided by 6, or 0.
        vector<int> left(6, 0);
        for (int i = 2; i < (int)picks.size(); i++) {
            int p = picks[i];
            if (left[p % 6] == 0) left[p % 6] = p;
        }
        for (int spare = x; spare <= 60000; spare++) {
            if (spare % 2 == 0 || spare % 3 == 0) {
                long long grown = total + spare;
                int need = (int)(grown % 6);
                int old = left[need];
                if (old > 0) {
                    *find(picks.begin(), picks.end(), old) = spare;
                    total = grown - old;
                    break;
                }
            }
        }
        return picks;
    }
};
