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
            // The two smallest sums differ by the size of one entry.
            long long gap = current[1] - current[0];
            map<long long, int> counts;  // copies of each sum that have no partner yet
            for (long long s : current) counts[s]++;
            vector<long long> smaller, larger;
            for (long long s : current) {
                if (counts[s] == 0) continue;  // already the partner of a smaller sum
                long long partner = s + gap;
                counts[s]--;
                counts[partner]--;
                smaller.push_back(s);
                larger.push_back(partner);
            }
            // The half that holds 0, the empty subset's sum, leaves the entry out.
            if (find(smaller.begin(), smaller.end(), 0LL) != smaller.end()) {
                answer.push_back((int)gap);
                current = smaller;
            } else {
                answer.push_back((int)-gap);
                current = larger;
            }
        }
        return answer;
    }
};
