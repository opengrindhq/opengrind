#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countTriplets(vector<int>& arr) {
        int n = arr.size();
        // prefix[m] is the XOR of the first m values. Two segments have equal XOR
        // exactly when prefix[i] == prefix[k + 1].
        vector<int> prefix(n + 1, 0);
        for (int m = 0; m < n; m++) prefix[m + 1] = prefix[m] ^ arr[m];
        unordered_map<int, long long> count;     // how many positions so far have each prefix value
        unordered_map<int, long long> indexSum;  // the sum of those positions
        long long answer = 0;
        for (int m = 0; m <= n; m++) {
            int v = prefix[m];
            if (count.count(v)) {
                // Each earlier position i with this value pairs with m; j can be any of the m - i - 1 positions between.
                answer += count[v] * (m - 1) - indexSum[v];
            }
            count[v] += 1;
            indexSum[v] += m;
        }
        return (int)answer;
    }
};
