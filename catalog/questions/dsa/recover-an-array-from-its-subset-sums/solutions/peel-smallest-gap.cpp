#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> recoverArray(int n, vector<int>& sums) {
        vector<long long> current(sums.begin(), sums.end());
        sort(current.begin(), current.end());
        vector<int> answer;
        for (int step = 0; step < n; step++) {
            // The smallest gap between neighbouring sums is the size of one entry.
            long long d = current[1] - current[0];
            map<long long, int> counts;
            for (long long s : current) counts[s]++;
            vector<long long> kept, shifted;
            for (long long s : current) {
                if (counts[s] == 0) continue;
                counts[s]--;
                counts[s + d]--;
                kept.push_back(s);
                shifted.push_back(s + d);
            }
            if (find(kept.begin(), kept.end(), 0LL) != kept.end()) {
                answer.push_back((int)d);
                current = kept;
            } else {
                answer.push_back((int)-d);
                current = shifted;
            }
        }
        return answer;
    }
};
