#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestPrefixWithKPrimes(vector<vector<int>>& queries) {
        int limit = 1;
        for (auto& q : queries) limit = max(limit, q[1]);
        vector<char> composite(limit + 1, 0);
        composite[0] = 1;
        composite[1] = 1;
        for (int i = 2; (long long)i * i <= limit; i++)
            if (!composite[i])
                for (int j = i * i; j <= limit; j += i) composite[j] = 1;
        vector<int> count(limit + 1, 0);
        for (int x = 1; x <= limit; x++) count[x] = count[x - 1] + (composite[x] ? 0 : 1);
        vector<int> answers;
        answers.reserve(queries.size());
        for (auto& q : queries) {
            int a = q[0], b = q[1], k = q[2];
            int target = count[a - 1] + k;
            if (target > count[b]) {
                answers.push_back(-1);
            } else {
                answers.push_back(static_cast<int>(lower_bound(count.begin(), count.end(), target) - count.begin()));
            }
        }
        return answers;
    }
};
