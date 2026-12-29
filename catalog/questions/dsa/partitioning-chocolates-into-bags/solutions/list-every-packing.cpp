#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(int n, int k) {
        const int MOD = 1000000007;
        vector<vector<string>> packings(1);  // each packing is a list of bags
        long long count = 0;
        for (int i = 1; i <= n; i++) {
            vector<vector<string>> grown;
            int left = n - i;  // chocolates still to come
            for (const vector<string>& packing : packings) {
                int bags = (int)packing.size();
                int missing = k - bags;
                if (missing <= left) {  // the chocolates still to come can open the missing bags
                    for (int b = 0; b < bags; b++) {
                        vector<string> joined = packing;
                        joined[b] += " " + to_string(i);
                        grown.push_back(joined);
                    }
                }
                if (missing > 0) {
                    vector<string> opened = packing;
                    opened.push_back(to_string(i));
                    grown.push_back(opened);
                }
                count = (long long)grown.size();
            }
            packings = grown;
        }
        return (int)(count % MOD);
    }
};
