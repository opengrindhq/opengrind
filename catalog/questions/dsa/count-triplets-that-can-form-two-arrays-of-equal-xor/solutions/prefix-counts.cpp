#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countTriplets(vector<int>& arr) {
        int n = arr.size();
        // prefix[m] is the XOR of the first m values, the running XOR at cut m.
        // Two parts have equal XOR exactly when prefix[i] == prefix[k + 1].
        vector<int> prefix(n + 1, 0);
        for (int m = 0; m < n; m++) prefix[m + 1] = prefix[m] ^ arr[m];
        unordered_map<int, long long> count;     // how many cuts so far have each running XOR
        unordered_map<int, long long> indexSum;  // the sum of those cuts
        long long answer = 0;
        for (int m = 0; m <= n; m++) {
            int v = prefix[m];
            long long starts = count[v];  // 0 when v is new
            long long startSum = indexSum[v];
            // A start at cut i leaves the middle cuts i + 1 to m - 1, which is last - i of them.
            long long last = m - 1;
            long long added = starts * last - startSum;
            answer += added;
            count[v] = starts + 1;
            indexSum[v] = startSum + m;
        }
        return (int)answer;
    }
};
