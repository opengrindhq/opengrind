#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int knightDialer(int n) {
        const long long MOD = 1000000007LL;
        // The digits one jump away from each digit. Every jump also works backwards, so these are the digits it comes from.
        vector<vector<int>> moves = {{4, 6}, {6, 8}, {7, 9}, {4, 8}, {0, 3, 9}, {}, {0, 1, 7}, {2, 6}, {1, 3}, {2, 4}};
        vector<vector<string>> ends_on(10);  // every number so far, kept by its last digit
        for (int digit = 0; digit < 10; digit++) ends_on[digit].push_back(to_string(digit));
        for (int jump = 1; jump < n; jump++) {
            vector<vector<string>> longer(10);
            for (int digit = 0; digit < 10; digit++) {
                for (int source : moves[digit]) {
                    for (const string& number : ends_on[source]) {
                        longer[digit].push_back(number + to_string(digit));
                    }
                }
            }
            ends_on = move(longer);
        }
        long long total = 0;
        for (const auto& numbers : ends_on) total += numbers.size();
        return (int)(total % MOD);
    }
};
