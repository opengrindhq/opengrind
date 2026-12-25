#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string stoneGameIii(vector<int>& values) {
        int n = values.size();
        // rest[i] is the total of the piles from i to the end.
        vector<long long> rest(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) rest[i] = rest[i + 1] + values[i];
        // lead[i] is how far ahead the player to move can finish from pile i onward.
        vector<long long> lead(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            vector<long long> options;  // how each choice, taking 1, 2 or 3 piles, would end
            for (int take = 1; take <= min(3, n - i); take++) {
                long long gain = rest[i] - rest[i + take];
                options.push_back(gain - lead[i + take]);
            }
            lead[i] = *max_element(options.begin(), options.end());
        }
        if (lead[0] > 0) return "Alice";
        if (lead[0] < 0) return "Bob";
        return "Tie";
    }
};
