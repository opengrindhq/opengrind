#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int similarPairs(vector<string>& words) {
        map<int, int> seen;
        int pairs = 0;
        for (const string& w : words) {
            int mask = 0;
            for (char c : w) {
                mask |= 1 << (c - 'a');
            }
            pairs += seen[mask];
            seen[mask]++;
        }
        return pairs;
    }
};
